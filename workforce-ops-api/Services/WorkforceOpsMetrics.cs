using Prometheus;

namespace workforce_ops_api.Services;

public static class WorkforceOpsMetrics
{
    public static readonly Counter ShiftSwapRequestsCreated = Metrics.CreateCounter(
        "workforce_ops_shift_swap_requests_created_total",
        "Total number of shift swap requests created through the API.");

    public static readonly Counter ShiftSwapApprovalsProcessed = Metrics.CreateCounter(
        "workforce_ops_shift_swap_approvals_processed_total",
        "Total number of shift swap approvals processed through the API.");
}
