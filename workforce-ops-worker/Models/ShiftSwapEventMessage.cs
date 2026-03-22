namespace workforce_ops_worker.Models;

public sealed class ShiftSwapEventMessage
{
    public string EventType { get; set; } = string.Empty;
    public string ShiftSwapId { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string RequestedShift { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Actor { get; set; } = string.Empty;
    public DateTimeOffset OccurredAt { get; set; }
}
