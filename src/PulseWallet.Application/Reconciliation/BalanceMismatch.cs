using PulseWallet.Domain.Shared;

namespace PulseWallet.Application.Reconciliation;

// A wallet whose stored balance doesn't agree with its ledger. LedgerBalance is incoming − outgoing over every entry;
// ForeignCurrencyEntries counts entries in another currency than the wallet's, which make that sum meaningless.
public record BalanceMismatch(
    Guid WalletId,
    Currency Currency,
    decimal StoredBalance,
    decimal LedgerBalance,
    int ForeignCurrencyEntries);