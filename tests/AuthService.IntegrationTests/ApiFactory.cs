using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.MsSql;
using Testcontainers.RabbitMq;

namespace AuthService.IntegrationTests;

/// <summary>
/// Boots the API against throw-away SQL Server and RabbitMQ containers (requires Docker).
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<AuthService.API.Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _sql = new MsSqlBuilder().Build();
    private readonly RabbitMqContainer _rabbit = new RabbitMqBuilder().Build();

    public async Task InitializeAsync()
    {
        await Task.WhenAll(_sql.StartAsync(), _rabbit.StartAsync());

        // Environment variables are read by WebApplication.CreateBuilder, i.e. before Program registers services.
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Development");
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", _sql.GetConnectionString());
        Environment.SetEnvironmentVariable("RabbitMQ__HostName", _rabbit.Hostname);
        Environment.SetEnvironmentVariable("RabbitMQ__Port", _rabbit.GetMappedPublicPort(5672).ToString());
        Environment.SetEnvironmentVariable("RabbitMQ__UserName", "guest");
        Environment.SetEnvironmentVariable("RabbitMQ__Password", "guest");
        Environment.SetEnvironmentVariable("Database__MigrateOnStartup", "true");
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await Task.WhenAll(_sql.DisposeAsync().AsTask(), _rabbit.DisposeAsync().AsTask());
    }
}
