using Microsoft.Extensions.Logging.Abstractions;
using PulseWallet.Application.Reconciliation;
using PulseWallet.Application.Reconciliation.RunReconciliation;
using PulseWallet.Domain.Shared;

namespace PulseWallet.Application.UnitTests.Reconciliation.RunReconciliation;

public sealed class RunReconciliationHandlerTests
{
    private static readonly DateTimeOffset StartedAt = new(2026, 12, 9, 2, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset FinishedAt = StartedAt.AddSeconds(3);

    private readonly IReconciliationQueries _queries = Substitute.For<IReconciliationQueries>();
    private readonly TimeProvider _timeProvider = Substitute.For<TimeProvider>();
    private readonly RunReconciliationHandler _handler;

    public RunReconciliationHandlerTests()
    {
        _timeProvider.GetUtcNow().Returns(StartedAt, FinishedAt);
        _queries.FindBalanceMismatchesAsync(Arg.Any<CancellationToken>()).Returns([]);
        _queries.FindTransferMismatchesAsync(Arg.Any<CancellationToken>()).Returns([]);

        _handler = new RunReconciliationHandler(_queries, _timeProvider, NullLogger<RunReconciliationHandler>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WithNoMismatches_ReturnsCleanReport()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        ReconciliationReport report = await _handler.HandleAsync(cancellationToken);

        Assert.True(report.IsClean);
        Assert.Equal(StartedAt, report.StartedAt);
        Assert.Equal(FinishedAt, report.FinishedAt);
        await _queries.Received(1).FindBalanceMismatchesAsync(cancellationToken);
        await _queries.Received(1).FindTransferMismatchesAsync(cancellationToken);
    }

    [Fact]
    public async Task HandleAsync_WithBalanceMismatch_ReportsIt()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        BalanceMismatch mismatch = new BalanceMismatch(Guid.CreateVersion7(), Currency.EUR, 100m, 90m, 0);
        _queries.FindBalanceMismatchesAsync(cancellationToken).Returns([mismatch]);

        ReconciliationReport report = await _handler.HandleAsync(cancellationToken);

        Assert.False(report.IsClean);
        Assert.Equal([mismatch], report.BalanceMismatches);
        Assert.Empty(report.TransferMismatches);
    }

    [Fact]
    public async Task HandleAsync_WithTransferMismatch_ReportsIt()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        TransferMismatch mismatch = new TransferMismatch(
            Guid.CreateVersion7(), DebitEntries: 1, MatchingDebits: 1, CreditEntries: 0, MatchingCredits: 0, OtherEntries: 0);
        _queries.FindTransferMismatchesAsync(cancellationToken).Returns([mismatch]);

        ReconciliationReport report = await _handler.HandleAsync(cancellationToken);

        Assert.False(report.IsClean);
        Assert.Empty(report.BalanceMismatches);
        Assert.Equal([mismatch], report.TransferMismatches);
    }
}