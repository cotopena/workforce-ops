namespace workforce_ops_api.DTOs;

public sealed record DashboardSummaryDto(
    int OpenIncidents,
    int CriticalIncidents,
    int PendingShiftSwaps,
    int ApprovedToday,
    string TechStack);
