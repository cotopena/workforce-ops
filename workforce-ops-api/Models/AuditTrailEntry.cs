using MongoDB.Bson.Serialization.Attributes;

namespace workforce_ops_api.Models;

public sealed class AuditTrailEntry
{
    [BsonId]
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Actor { get; set; } = string.Empty;
    public DateTimeOffset OccurredAt { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = [];
}
