namespace PulseWallet.Application.Reconciliation;

// A transfer whose ledger entries aren't exactly one debit and one credit that match it.
// "Matching" means on the right wallet, with the right amount and currency: a debit of Transfer.Amount on the source
// wallet, a credit of Transfer.ReceivedAmount on the destination (they differ in a cross-currency transfer).
// The raw counts are kept, not a verdict, so the report shows what was found: 0 debits, 2 credits, a wrong amount, ...
public record TransferMismatch(
    Guid TransferId,
    int DebitEntries,
    int MatchingDebits,
    int CreditEntries,
    int MatchingCredits,
    int OtherEntries);