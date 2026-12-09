using Microsoft.EntityFrameworkCore;
using PulseWallet.Application.Reconciliation;
using PulseWallet.Domain.Ledger;

namespace PulseWallet.Infrastructure.Persistence.Queries;

// Each method is one SELECT (correlated subqueries, no client-side work), so it reads one consistent snapshot.
// Both scan everything on every run: fine at this size. A large ledger would check incrementally instead,
// from a checkpoint of the last reconciled entry, or against a daily closing balance per wallet.
internal sealed class ReconciliationQueries : IReconciliationQueries
{
    private readonly PulseWalletDbContext _dbContext;

    public ReconciliationQueries(PulseWalletDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<BalanceMismatch>> FindBalanceMismatchesAsync(CancellationToken cancellationToken)
    {
        // Per wallet, a seek on the (WalletId, CreatedAt) index. Sum over no entries is 0 (EF adds the COALESCE),
        // so a new wallet with a zero balance reconciles.
        return await _dbContext.Wallets
            .Select(w => new
            {
                w.Id,
                w.Currency,
                w.Balance,
                LedgerBalance = _dbContext.LedgerEntries
                    .Where(e => e.WalletId == w.Id)
                    .Sum(e => e.Type == LedgerEntryType.TopUp || e.Type == LedgerEntryType.TransferIn
                        ? e.Amount.Amount
                        : -e.Amount.Amount),
                ForeignCurrencyEntries = _dbContext.LedgerEntries
                    .Count(e => e.WalletId == w.Id && e.Amount.Currency != w.Currency)
            })
            .Where(w => w.Balance != w.LedgerBalance || w.ForeignCurrencyEntries > 0)
            .OrderBy(w => w.Id)
            .Select(w => new BalanceMismatch(w.Id, w.Currency, w.Balance, w.LedgerBalance, w.ForeignCurrencyEntries))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TransferMismatch>> FindTransferMismatchesAsync(CancellationToken cancellationToken)
    {
        // Per transfer, seeks on the TransferId index. A debit matches when it's on the source wallet for exactly
        // Transfer.Amount; a credit when it's on the destination for exactly Transfer.ReceivedAmount (the converted
        // amount in a cross-currency transfer). Entries are only ever linked to a transfer by Transfer.Execute,
        // so anything but one of each is a bug, including a top-up or withdrawal that carries a TransferId.
        return await _dbContext.Transfers
            .Select(t => new
            {
                t.Id,
                DebitEntries = _dbContext.LedgerEntries
                    .Count(e => e.TransferId == t.Id && e.Type == LedgerEntryType.TransferOut),
                MatchingDebits = _dbContext.LedgerEntries
                    .Count(e => e.TransferId == t.Id
                                && e.Type == LedgerEntryType.TransferOut
                                && e.WalletId == t.SourceWalletId
                                && e.Amount.Amount == t.Amount.Amount
                                && e.Amount.Currency == t.Amount.Currency),
                CreditEntries = _dbContext.LedgerEntries
                    .Count(e => e.TransferId == t.Id && e.Type == LedgerEntryType.TransferIn),
                MatchingCredits = _dbContext.LedgerEntries
                    .Count(e => e.TransferId == t.Id
                                && e.Type == LedgerEntryType.TransferIn
                                && e.WalletId == t.DestinationWalletId
                                && e.Amount.Amount == t.ReceivedAmount.Amount
                                && e.Amount.Currency == t.ReceivedAmount.Currency),
                OtherEntries = _dbContext.LedgerEntries
                    .Count(e => e.TransferId == t.Id
                                && e.Type != LedgerEntryType.TransferOut
                                && e.Type != LedgerEntryType.TransferIn)
            })
            .Where(t => t.DebitEntries != 1
                        || t.MatchingDebits != 1
                        || t.CreditEntries != 1
                        || t.MatchingCredits != 1
                        || t.OtherEntries != 0)
            .OrderBy(t => t.Id)
            .Select(t => new TransferMismatch(
                t.Id, t.DebitEntries, t.MatchingDebits, t.CreditEntries, t.MatchingCredits, t.OtherEntries))
            .ToListAsync(cancellationToken);
    }
}