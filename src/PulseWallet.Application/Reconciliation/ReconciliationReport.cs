namespace PulseWallet.Application.Reconciliation;

public record ReconciliationReport(
    DateTimeOffset StartedAt,
    DateTimeOffset FinishedAt,
    IReadOnlyList<BalanceMismatch> BalanceMismatches,
    IReadOnlyList<TransferMismatch> TransferMismatches)
{
    public bool IsClean => BalanceMismatches.Count == 0 && TransferMismatches.Count == 0;
}