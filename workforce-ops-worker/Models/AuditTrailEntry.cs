using MongoDB.Bson.Serialization.Attributes;

namespace workforce_ops_worker.Models;

public sealed class AuditTrailEntry
{
    [BsonId]
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string EntityType { get; set; } = "shiftSwap";
    public string EntityId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Actor { get; set; } = "worker";
    public DateTimeOffset OccurredAt { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = [];
}
