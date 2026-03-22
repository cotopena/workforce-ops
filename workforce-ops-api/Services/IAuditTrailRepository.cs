using workforce_ops_api.Models;

namespace workforce_ops_api.Services;

public interface IAuditTrailRepository
{
    Task<IReadOnlyList<AuditTrailEntry>> GetAsync(string entityType, string entityId, CancellationToken cancellationToken = default);
    Task AppendAsync(AuditTrailEntry entry, CancellationToken cancellationToken = default);
}
