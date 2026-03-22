namespace workforce_ops_api.DTOs;

public sealed class CreateShiftSwapRequestDto
{
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string OriginalShift { get; set; } = string.Empty;
    public string RequestedShift { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}
