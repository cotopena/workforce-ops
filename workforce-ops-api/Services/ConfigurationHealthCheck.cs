using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using workforce_ops_api.Configuration;

namespace workforce_ops_api.Services;

public sealed class ConfigurationHealthCheck(
    IConfiguration configuration,
    IOptions<MongoOptions> mongoOptions,
    IOptions<RabbitMqOptions> rabbitMqOptions) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var provider = configuration["DatabaseProvider"] ?? "InMemory";
        var data = new Dictionary<string, object>
        {
            ["databaseProvider"] = provider,
            ["mongoEnabled"] = mongoOptions.Value.Enabled,
            ["rabbitMqEnabled"] = rabbitMqOptions.Value.Enabled
        };

        return Task.FromResult(HealthCheckResult.Healthy("MVP configuration loaded.", data));
    }
}
