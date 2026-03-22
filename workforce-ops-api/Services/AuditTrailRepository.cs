using System.Collections.Concurrent;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using workforce_ops_api.Configuration;
using workforce_ops_api.Models;

namespace workforce_ops_api.Services;

public sealed class AuditTrailRepository : IAuditTrailRepository
{
    private static readonly ConcurrentDictionary<string, List<AuditTrailEntry>> MemoryStore = new();

    private readonly IMongoCollection<AuditTrailEntry>? collection;
    private readonly ILogger<AuditTrailRepository> logger;

    public AuditTrailRepository(IOptions<MongoOptions> options, ILogger<AuditTrailRepository> logger)
    {
        this.logger = logger;
        var settings = options.Value;

        if (!settings.Enabled || string.IsNullOrWhiteSpace(settings.ConnectionString))
        {
            logger.LogInformation("MongoDB audit trail is disabled. Using in-memory audit store.");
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
            logger.LogWarning(ex, "Falling back to in-memory audit store because MongoDB could not be initialized.");
        }
    }

    public async Task<IReadOnlyList<AuditTrailEntry>> GetAsync(
        string entityType,
        string entityId,
        CancellationToken cancellationToken = default)
    {
        if (collection is not null)
        {
            var results = await collection.Find(x => x.EntityType == entityType && x.EntityId == entityId)
                .SortByDescending(x => x.OccurredAt)
                .ToListAsync(cancellationToken);

            return results;
        }

        var key = BuildKey(entityType, entityId);
        return MemoryStore.TryGetValue(key, out var entries)
            ? entries.OrderByDescending(x => x.OccurredAt).ToList()
            : [];
    }

    public async Task AppendAsync(AuditTrailEntry entry, CancellationToken cancellationToken = default)
    {
        if (collection is not null)
        {
            await collection.InsertOneAsync(entry, cancellationToken: cancellationToken);
            return;
        }

        var key = BuildKey(entry.EntityType, entry.EntityId);
        var entries = MemoryStore.GetOrAdd(key, _ => []);
        lock (entries)
        {
            entries.Add(entry);
        }
    }

    private static string BuildKey(string entityType, string entityId) => $"{entityType}:{entityId}";
}
