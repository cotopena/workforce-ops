using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using workforce_ops_api.Data;
using workforce_ops_api.DTOs;
using workforce_ops_api.Models;

namespace workforce_ops_api.Controllers;

[ApiController]
[Route("api/dashboard")]
public sealed class DashboardController(WorkforceOpsDbContext db) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary(CancellationToken cancellationToken)
    {
        var openIncidents = await db.Incidents.CountAsync(
            x => x.Status != IncidentStatus.Resolved,
            cancellationToken);

        var criticalIncidents = await db.Incidents.CountAsync(
            x => x.Severity == IncidentSeverity.Critical,
            cancellationToken);

        var pendingShiftSwaps = await db.ShiftSwaps.CountAsync(
            x => x.Status == ShiftSwapStatus.Pending,
            cancellationToken);

        var approvedToday = await db.ShiftSwaps.CountAsync(
            x => x.ApprovedAt != null && x.ApprovedAt >= DateTimeOffset.UtcNow.Date,
            cancellationToken);

        return Ok(new DashboardSummaryDto(
            openIncidents,
            criticalIncidents,
            pendingShiftSwaps,
            approvedToday,
            "Angular | ASP.NET Core | C# | PostgreSQL | MongoDB | RabbitMQ | Grafana | Prometheus"));
    }
}
