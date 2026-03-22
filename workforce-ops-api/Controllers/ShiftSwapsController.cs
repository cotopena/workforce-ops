using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using workforce_ops_api.Data;
using workforce_ops_api.DTOs;
using workforce_ops_api.Models;
using workforce_ops_api.Services;

namespace workforce_ops_api.Controllers;

[ApiController]
[Route("api/shift-swaps")]
public sealed class ShiftSwapsController(
    WorkforceOpsDbContext db,
    IAuditTrailRepository auditTrailRepository,
    IEventPublisher eventPublisher) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var shiftSwaps = await db.ShiftSwaps
            .OrderByDescending(x => x.RequestedAt)
            .ToListAsync(cancellationToken);

        return Ok(shiftSwaps);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var shiftSwap = await db.ShiftSwaps.FindAsync([id], cancellationToken);
        return shiftSwap is null ? NotFound() : Ok(shiftSwap);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateShiftSwapRequestDto request,
        CancellationToken cancellationToken)
    {
        var shiftSwap = new ShiftSwapRequest
        {
            EmployeeName = request.EmployeeName.Trim(),
            EmployeeId = request.EmployeeId.Trim(),
            OriginalShift = request.OriginalShift.Trim(),
            RequestedShift = request.RequestedShift.Trim(),
            Reason = request.Reason.Trim(),
            RequestedAt = DateTimeOffset.UtcNow
        };

        db.ShiftSwaps.Add(shiftSwap);
        await db.SaveChangesAsync(cancellationToken);

        await auditTrailRepository.AppendAsync(new AuditTrailEntry
        {
            EntityType = "shiftSwap",
            EntityId = shiftSwap.Id.ToString(),
            EventType = "shift_swap_requested",
            Summary = $"{shiftSwap.EmployeeName} requested a shift swap to {shiftSwap.RequestedShift}.",
            Actor = shiftSwap.EmployeeName,
            OccurredAt = shiftSwap.RequestedAt,
            Metadata =
            {
                ["employeeId"] = shiftSwap.EmployeeId,
                ["originalShift"] = shiftSwap.OriginalShift,
                ["requestedShift"] = shiftSwap.RequestedShift
            }
        }, cancellationToken);

        await eventPublisher.PublishAsync(new ShiftSwapEventMessage
        {
            EventType = "shift_swap_requested",
            ShiftSwapId = shiftSwap.Id.ToString(),
            EmployeeName = shiftSwap.EmployeeName,
            RequestedShift = shiftSwap.RequestedShift,
            Status = shiftSwap.Status.ToString(),
            Actor = shiftSwap.EmployeeName,
            OccurredAt = shiftSwap.RequestedAt
        }, cancellationToken);

        WorkforceOpsMetrics.ShiftSwapRequestsCreated.Inc();

        return CreatedAtAction(nameof(GetById), new { id = shiftSwap.Id }, shiftSwap);
    }

    [HttpPost("{id:int}/approve")]
    public async Task<IActionResult> Approve(
        int id,
        [FromBody] ApproveShiftSwapRequestDto request,
        CancellationToken cancellationToken)
    {
        var shiftSwap = await db.ShiftSwaps.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (shiftSwap is null)
        {
            return NotFound();
        }

        shiftSwap.Status = ShiftSwapStatus.Approved;
        shiftSwap.ApproverName = request.ApproverName.Trim();
        shiftSwap.ManagerNote = request.Note.Trim();
        shiftSwap.ApprovedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        await auditTrailRepository.AppendAsync(new AuditTrailEntry
        {
            EntityType = "shiftSwap",
            EntityId = shiftSwap.Id.ToString(),
            EventType = "shift_swap_approved",
            Summary = $"{shiftSwap.EmployeeName}'s shift swap was approved by {shiftSwap.ApproverName}.",
            Actor = shiftSwap.ApproverName ?? "manager",
            OccurredAt = shiftSwap.ApprovedAt.Value,
            Metadata =
            {
                ["requestedShift"] = shiftSwap.RequestedShift,
                ["managerNote"] = shiftSwap.ManagerNote ?? string.Empty
            }
        }, cancellationToken);

        await eventPublisher.PublishAsync(new ShiftSwapEventMessage
        {
            EventType = "shift_swap_approved",
            ShiftSwapId = shiftSwap.Id.ToString(),
            EmployeeName = shiftSwap.EmployeeName,
            RequestedShift = shiftSwap.RequestedShift,
            Status = shiftSwap.Status.ToString(),
            Actor = shiftSwap.ApproverName ?? "manager",
            OccurredAt = shiftSwap.ApprovedAt.Value
        }, cancellationToken);

        WorkforceOpsMetrics.ShiftSwapApprovalsProcessed.Inc();

        return Ok(shiftSwap);
    }
}
