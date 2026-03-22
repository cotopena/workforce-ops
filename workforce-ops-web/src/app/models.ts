export interface DashboardSummary {
  openIncidents: number;
  criticalIncidents: number;
  pendingShiftSwaps: number;
  approvedToday: number;
  techStack: string;
}

export interface ShiftCoverageIncident {
  id: number;
  title: string;
  teamName: string;
  shiftDate: string;
  severity: 'Low' | 'Medium' | 'High' | 'Critical';
  status: 'Open' | 'Investigating' | 'Resolved';
  missingEmployeesCount: number;
  primaryAction: string;
  assignedManager: string;
  createdAt: string;
}

export interface ShiftSwapRequest {
  id: number;
  employeeName: string;
  employeeId: string;
  originalShift: string;
  requestedShift: string;
  reason: string;
  status: 'Pending' | 'Approved' | 'Denied';
  managerNote?: string | null;
  approverName?: string | null;
  requestedAt: string;
  approvedAt?: string | null;
}

export interface CreateShiftSwapRequest {
  employeeName: string;
  employeeId: string;
  originalShift: string;
  requestedShift: string;
  reason: string;
}

export interface ApproveShiftSwapRequest {
  approverName: string;
  note: string;
}

export interface AuditTrailEntry {
  id: string;
  entityType: string;
  entityId: string;
  eventType: string;
  summary: string;
  actor: string;
  occurredAt: string;
  metadata: Record<string, string>;
}
