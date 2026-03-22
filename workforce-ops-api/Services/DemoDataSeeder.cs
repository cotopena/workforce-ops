using Microsoft.EntityFrameworkCore;
using workforce_ops_api.Data;
using workforce_ops_api.Models;

namespace workforce_ops_api.Services;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<WorkforceOpsDbContext>();
        var audit = services.GetRequiredService<IAuditTrailRepository>();

        await db.Database.EnsureCreatedAsync();

        if (!await db.Incidents.AnyAsync())
        {
            db.Incidents.AddRange(
                new ShiftCoverageIncident
                {
                    Title = "Night shift coverage below target",
                    TeamName = "Distribution Center East",
                    ShiftDate = DateTimeOffset.UtcNow.AddHours(8),
                    Severity = IncidentSeverity.High,
                    Status = IncidentStatus.Open,
                    MissingEmployeesCount = 3,
                    PrimaryAction = "Review approved swaps before escalating to agency staffing.",
                    AssignedManager = "Avery Chen",
                    CreatedAt = DateTimeOffset.UtcNow.AddHours(-7)
                },
                new ShiftCoverageIncident
                {
                    Title = "Two supervisors marked unavailable for payroll close",
                    TeamName = "Payroll Operations",
                    ShiftDate = DateTimeOffset.UtcNow.AddHours(18),
                    Severity = IncidentSeverity.Critical,
                    Status = IncidentStatus.Investigating,
                    MissingEmployeesCount = 2,
                    PrimaryAction = "Rebalance shift leads and notify payroll services manager.",
                    AssignedManager = "Priya Nair",
                    CreatedAt = DateTimeOffset.UtcNow.AddHours(-2)
                },
                new ShiftCoverageIncident
                {
                    Title = "Weekend open shift requires certification match",
                    TeamName = "Field Service South",
                    ShiftDate = DateTimeOffset.UtcNow.AddDays(1),
                    Severity = IncidentSeverity.Medium,
                    Status = IncidentStatus.Open,
                    MissingEmployeesCount = 1,
                    PrimaryAction = "Route request to certified technician queue.",
                    AssignedManager = "Noah Ramirez",
                    CreatedAt = DateTimeOffset.UtcNow.AddHours(-14)
                });
        }

        if (!await db.ShiftSwaps.AnyAsync())
        {
            db.ShiftSwaps.AddRange(
                new ShiftSwapRequest
                {
                    EmployeeName = "Jordan Lee",
                    EmployeeId = "W-1008",
                    OriginalShift = "2026-03-22 Day Shift",
                    RequestedShift = "2026-03-23 Swing Shift",
                    Reason = "Trade requested for certification workshop.",
                    Status = ShiftSwapStatus.Pending,
                    RequestedAt = DateTimeOffset.UtcNow.AddHours(-5)
                },
                new ShiftSwapRequest
                {
                    EmployeeName = "Maya Patel",
                    EmployeeId = "W-1014",
                    OriginalShift = "2026-03-22 Night Shift",
                    RequestedShift = "2026-03-24 Day Shift",
                    Reason = "Requested family-care accommodation.",
                    Status = ShiftSwapStatus.Approved,
                    ManagerNote = "Approved because certified backup coverage exists.",
                    ApproverName = "Avery Chen",
                    RequestedAt = DateTimeOffset.UtcNow.AddHours(-20),
                    ApprovedAt = DateTimeOffset.UtcNow.AddHours(-19)
                });
        }

        await db.SaveChangesAsync();

        foreach (var swap in await db.ShiftSwaps.AsNoTracking().ToListAsync())
        {
            var existingEntries = await audit.GetAsync("shiftSwap", swap.Id.ToString());
            if (existingEntries.Count > 0)
            {
                continue;
            }

            await audit.AppendAsync(new AuditTrailEntry
            {
                EntityType = "shiftSwap",
                EntityId = swap.Id.ToString(),
                EventType = "shift_swap_seeded",
                Summary = $"Seeded shift swap request for {swap.EmployeeName}.",
                Actor = "system",
                OccurredAt = swap.RequestedAt,
                Metadata =
                {
                    ["status"] = swap.Status.ToString(),
                    ["requestedShift"] = swap.RequestedShift
                }
            });

            if (swap.Status == ShiftSwapStatus.Approved && swap.ApprovedAt is not null)
            {
                await audit.AppendAsync(new AuditTrailEntry
                {
                    EntityType = "shiftSwap",
                    EntityId = swap.Id.ToString(),
                    EventType = "shift_swap_approved",
                    Summary = $"{swap.EmployeeName}'s swap request was approved.",
                    Actor = swap.ApproverName ?? "manager",
                    OccurredAt = swap.ApprovedAt.Value,
                    Metadata =
                    {
                        ["status"] = swap.Status.ToString(),
                        ["managerNote"] = swap.ManagerNote ?? string.Empty
                    }
                });
            }
        }
    }
}
