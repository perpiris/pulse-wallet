using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PulseWallet.Application.Reconciliation.RunReconciliation;

namespace PulseWallet.Infrastructure.Reconciliation;

// Runs the reconciliation once at startup and then on a fixed interval, inside the API process.
// With several instances each one runs it too: harmless, because it only reads, but the work and the reports are
// duplicated. A lock in the database (sp_getapplock), or a separate worker process, would fix that if it matters.
public sealed partial class ReconciliationService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly TimeProvider _timeProvider;
    private readonly TimeSpan _interval;
    private readonly ILogger<ReconciliationService> _logger;

    public ReconciliationService(
        IServiceScopeFactory scopeFactory,
        TimeProvider timeProvider,
        TimeSpan interval,
        ILogger<ReconciliationService> logger)
    {
        _scopeFactory = scopeFactory;
        _timeProvider = timeProvider;
        _interval = interval;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // The first run doesn't wait for a tick: with a daily interval and frequent restarts (development, deployments)
        // it would otherwise rarely run at all. It runs after startup, not during it, so it never delays the server.
        using PeriodicTimer timer = new PeriodicTimer(_interval, _timeProvider);

        do
        {
            await RunOnceAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RunOnceAsync(CancellationToken stoppingToken)
    {
        try
        {
            // A hosted service is a singleton, the handler and its DbContext are scoped: a fresh scope per run.
            await using AsyncServiceScope scope = _scopeFactory.CreateAsyncScope();
            RunReconciliationHandler handler = scope.ServiceProvider.GetRequiredService<RunReconciliationHandler>();
            await handler.HandleAsync(stoppingToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // An unhandled exception in a BackgroundService stops the whole host. A failed run (database down,
            // timeout) is not a reason to stop serving requests; the next tick tries again.
            LogRunFailed(exception);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Reconciliation run failed; trying again at the next interval")]
    private partial void LogRunFailed(Exception exception);
}