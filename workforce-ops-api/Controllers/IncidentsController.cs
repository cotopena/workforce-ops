using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using workforce_ops_api.Data;

namespace workforce_ops_api.Controllers;

[ApiController]
[Route("api/incidents")]
public sealed class IncidentsController(WorkforceOpsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var incidents = await db.Incidents
            .OrderByDescending(x => x.Severity)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(incidents);
    }
}
