namespace PulseWallet.Application.Reconciliation;

// Read-only checks of the books. Each one is a single SQL statement: under read committed snapshot isolation a
// statement sees one consistent snapshot, and a balance and its ledger entry are committed together, so a money
// movement in progress can never show up as a false mismatch. Only mismatches come back, so a clean run returns
// nothing however many wallets there are.
public interface IReconciliationQueries
{
    Task<IReadOnlyList<BalanceMismatch>> FindBalanceMismatchesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<TransferMismatch>> FindTransferMismatchesAsync(CancellationToken cancellationToken);
}