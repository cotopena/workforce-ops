namespace workforce_ops_api.Models;

public sealed class ShiftSwapRequest
{
    public int Id { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string OriginalShift { get; set; } = string.Empty;
    public string RequestedShift { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public ShiftSwapStatus Status { get; set; } = ShiftSwapStatus.Pending;
    public string? ManagerNote { get; set; }
    public string? ApproverName { get; set; }
    public DateTimeOffset RequestedAt { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
}
