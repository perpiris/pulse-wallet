using System.Diagnostics;
using Microsoft.Extensions.Logging;
using PulseWallet.Application.Telemetry;
using PulseWallet.Domain.Shared;

namespace PulseWallet.Application.Reconciliation.RunReconciliation;

// Checks that the books agree with themselves and reports what doesn't. It never changes anything: a mismatch means
// a bug or a manual edit, and money is only corrected by a person, with a new entry (a reversal, #19), never by
// overwriting a balance. Guessing which side is right (the balance or the ledger) would hide the bug instead.
public sealed partial class RunReconciliationHandler
{
    private readonly IReconciliationQueries _queries;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<RunReconciliationHandler> _logger;

    public RunReconciliationHandler(
        IReconciliationQueries queries,
        TimeProvider timeProvider,
        ILogger<RunReconciliationHandler> logger)
    {
        _queries = queries;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<ReconciliationReport> HandleAsync(CancellationToken cancellationToken)
    {
        using Activity? activity = PulseWalletTelemetry.ActivitySource.StartActivity("RunReconciliation");

        DateTimeOffset startedAt = _timeProvider.GetUtcNow();

        IReadOnlyList<BalanceMismatch> balanceMismatches = await _queries.FindBalanceMismatchesAsync(cancellationToken);
        IReadOnlyList<TransferMismatch> transferMismatches = await _queries.FindTransferMismatchesAsync(cancellationToken);

        ReconciliationReport report = new ReconciliationReport(
            startedAt, _timeProvider.GetUtcNow(), balanceMismatches, transferMismatches);

        activity?.SetTag(PulseWalletTags.ReconciliationBalanceMismatches, balanceMismatches.Count);
        activity?.SetTag(PulseWalletTags.ReconciliationTransferMismatches, transferMismatches.Count);

        // One error per mismatch, with its numbers as properties: each one is something a person has to look at,
        // and an alert on "level = Error" picks them up without parsing the summary.
        foreach (BalanceMismatch mismatch in balanceMismatches)
        {
            LogBalanceMismatch(
                mismatch.WalletId,
                mismatch.StoredBalance,
                mismatch.Currency,
                mismatch.LedgerBalance,
                mismatch.ForeignCurrencyEntries);
        }

        foreach (TransferMismatch mismatch in transferMismatches)
        {
            LogTransferMismatch(
                mismatch.TransferId,
                mismatch.DebitEntries,
                mismatch.MatchingDebits,
                mismatch.CreditEntries,
                mismatch.MatchingCredits,
                mismatch.OtherEntries);
        }

        if (report.IsClean)
        {
            LogClean(report.FinishedAt - report.StartedAt);
        }
        else
        {
            activity?.SetStatus(ActivityStatusCode.Error, "The books don't reconcile.");
            LogNotClean(balanceMismatches.Count, transferMismatches.Count, report.FinishedAt - report.StartedAt);
        }

        return report;
    }

    [LoggerMessage(Level = LogLevel.Error,
        Message = "Reconciliation: wallet {WalletId} has a balance of {StoredBalance} {Currency}, but its ledger adds up "
                  + "to {LedgerBalance} ({ForeignCurrencyEntries} entries in another currency)")]
    private partial void LogBalanceMismatch(
        Guid walletId,
        decimal storedBalance,
        Currency currency,
        decimal ledgerBalance,
        int foreignCurrencyEntries);

    [LoggerMessage(Level = LogLevel.Error,
        Message = "Reconciliation: transfer {TransferId} doesn't match its ledger entries: {DebitEntries} debits "
                  + "({MatchingDebits} matching), {CreditEntries} credits ({MatchingCredits} matching), "
                  + "{OtherEntries} entries of another type; expected exactly one matching debit and one matching credit")]
    private partial void LogTransferMismatch(
        Guid transferId,
        int debitEntries,
        int matchingDebits,
        int creditEntries,
        int matchingCredits,
        int otherEntries);

    [LoggerMessage(Level = LogLevel.Information, Message = "Reconciliation finished in {Duration}: the books reconcile")]
    private partial void LogClean(TimeSpan duration);

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "Reconciliation finished in {Duration}: {BalanceMismatches} wallet and {TransferMismatches} transfer "
                  + "mismatches found; nothing was changed")]
    private partial void LogNotClean(int balanceMismatches, int transferMismatches, TimeSpan duration);
}