using Microsoft.Extensions.Hosting;
using Raven.Migrations;

namespace Infrastructure.RavenDb;

public class MigrationBackgroundService : IHostedService
{
    private readonly MigrationRunner _runner;

    public MigrationBackgroundService(MigrationRunner runner)
    {
        _runner = runner;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _runner.Run();
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}