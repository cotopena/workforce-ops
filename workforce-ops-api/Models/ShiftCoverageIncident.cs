namespace workforce_ops_api.Models;

public sealed class ShiftCoverageIncident
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TeamName { get; set; } = string.Empty;
    public DateTimeOffset ShiftDate { get; set; }
    public IncidentSeverity Severity { get; set; }
    public IncidentStatus Status { get; set; }
    public int MissingEmployeesCount { get; set; }
    public string PrimaryAction { get; set; } = string.Empty;
    public string AssignedManager { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
