using Microsoft.AspNetCore.Mvc;
using workforce_ops_api.Services;

namespace workforce_ops_api.Controllers;

[ApiController]
[Route("api/audit")]
public sealed class AuditController(IAuditTrailRepository auditTrailRepository) : ControllerBase
{
    [HttpGet("{entityType}/{entityId}")]
    public async Task<IActionResult> Get(
        string entityType,
        string entityId,
        CancellationToken cancellationToken)
    {
        var auditEntries = await auditTrailRepository.GetAsync(entityType, entityId, cancellationToken);
        return Ok(auditEntries);
    }
}
