using Microsoft.Extensions.Options;
using MongoDB.Driver;
using workforce_ops_worker.Configuration;
using workforce_ops_worker.Models;

namespace workforce_ops_worker.Services;

public sealed class MongoAuditTrailWriter
{
    private readonly IMongoCollection<AuditTrailEntry>? collection;
    private readonly ILogger<MongoAuditTrailWriter> logger;

    public MongoAuditTrailWriter(
        IOptions<MongoOptions> options,
        ILogger<MongoAuditTrailWriter> logger)
    {
        this.logger = logger;

        var settings = options.Value;
        if (!settings.Enabled || string.IsNullOrWhiteSpace(settings.ConnectionString))
        {
            logger.LogInformation("MongoDB is disabled for worker audit writes.");
            return;
        }

        try
        {
            var client = new MongoClient(settings.ConnectionString);
            collection = client
                .GetDatabase(settings.DatabaseName)
                .GetCollection<AuditTrailEntry>(settings.CollectionName);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "MongoDB writer could not initialize. Worker will log events only.");
        }
    }

    public async Task AppendWorkerEntryAsync(ShiftSwapEventMessage message, CancellationToken cancellationToken)
    {
        if (collection is null)
        {
            logger.LogInformation(
                "Processed {EventType} for shift swap {ShiftSwapId}. MongoDB persistence is unavailable.",
                message.EventType,
                message.ShiftSwapId);
            return;
        }

        await collection.InsertOneAsync(new AuditTrailEntry
        {
            EntityId = message.ShiftSwapId,
            EventType = $"{message.EventType}_processed",
            Summary = $"Worker processed {message.EventType} for {message.EmployeeName}.",
            Actor = "worker",
            OccurredAt = DateTimeOffset.UtcNow,
            Metadata =
            {
                ["requestedShift"] = message.RequestedShift,
                ["status"] = message.Status
            }
        }, cancellationToken: cancellationToken);
    }
}
