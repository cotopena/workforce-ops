import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, delay, map, of } from 'rxjs';
import {
  ApproveShiftSwapRequest,
  AuditTrailEntry,
  CreateShiftSwapRequest,
  DashboardSummary,
  ShiftCoverageIncident,
  ShiftSwapRequest
} from './models';

@Injectable({ providedIn: 'root' })
export class WorkforceOpsApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:8080/api';

  private readonly fallbackSummary: DashboardSummary = {
    openIncidents: 3,
    criticalIncidents: 1,
    pendingShiftSwaps: 1,
    approvedToday: 1,
    techStack: 'Angular | ASP.NET Core | C# | PostgreSQL | MongoDB | RabbitMQ | Grafana | Prometheus'
  };

  private readonly fallbackIncidents: ShiftCoverageIncident[] = [
    {
      id: 1,
      title: 'Night shift coverage below target',
      teamName: 'Distribution Center East',
      shiftDate: '2026-03-22T08:00:00Z',
      severity: 'High',
      status: 'Open',
      missingEmployeesCount: 3,
      primaryAction: 'Review approved swaps before escalating to agency staffing.',
      assignedManager: 'Avery Chen',
      createdAt: '2026-03-21T12:00:00Z'
    },
    {
      id: 2,
      title: 'Two supervisors marked unavailable for payroll close',
      teamName: 'Payroll Operations',
      shiftDate: '2026-03-22T18:00:00Z',
      severity: 'Critical',
      status: 'Investigating',
      missingEmployeesCount: 2,
      primaryAction: 'Rebalance shift leads and notify payroll services manager.',
      assignedManager: 'Priya Nair',
      createdAt: '2026-03-21T17:00:00Z'
    }
  ];

  private readonly fallbackShiftSwaps: ShiftSwapRequest[] = [
    {
      id: 1,
      employeeName: 'Jordan Lee',
      employeeId: 'W-1008',
      originalShift: '2026-03-22 Day Shift',
      requestedShift: '2026-03-23 Swing Shift',
      reason: 'Trade requested for certification workshop.',
      status: 'Pending',
      requestedAt: '2026-03-21T14:00:00Z'
    },
    {
      id: 2,
      employeeName: 'Maya Patel',
      employeeId: 'W-1014',
      originalShift: '2026-03-22 Night Shift',
      requestedShift: '2026-03-24 Day Shift',
      reason: 'Requested family-care accommodation.',
      status: 'Approved',
      approverName: 'Avery Chen',
      managerNote: 'Approved because certified backup coverage exists.',
      requestedAt: '2026-03-20T21:00:00Z',
      approvedAt: '2026-03-20T22:00:00Z'
    }
  ];

  getSummary() {
    return this.http.get<DashboardSummary>(`${this.baseUrl}/dashboard/summary`).pipe(
      catchError(() => of(this.fallbackSummary).pipe(delay(150)))
    );
  }

  getIncidents() {
    return this.http.get<ShiftCoverageIncident[]>(`${this.baseUrl}/incidents`).pipe(
      catchError(() => of(this.fallbackIncidents).pipe(delay(150)))
    );
  }

  getShiftSwaps() {
    return this.http.get<ShiftSwapRequest[]>(`${this.baseUrl}/shift-swaps`).pipe(
      catchError(() => of(this.fallbackShiftSwaps).pipe(delay(150)))
    );
  }

  getAuditTrail(entityType: string, entityId: string) {
    return this.http.get<AuditTrailEntry[]>(`${this.baseUrl}/audit/${entityType}/${entityId}`).pipe(
      catchError(() => of(this.buildFallbackAudit(entityId)).pipe(delay(100)))
    );
  }

  createShiftSwap(payload: CreateShiftSwapRequest) {
    return this.http.post<ShiftSwapRequest>(`${this.baseUrl}/shift-swaps`, payload).pipe(
      catchError(() =>
        of({
          id: Math.floor(Math.random() * 1000) + 10,
          ...payload,
          status: 'Pending' as const,
          requestedAt: new Date().toISOString(),
          approvedAt: null,
          approverName: null,
          managerNote: null
        }).pipe(delay(180))
      )
    );
  }

  approveShiftSwap(id: number, payload: ApproveShiftSwapRequest) {
    return this.http.post<ShiftSwapRequest>(`${this.baseUrl}/shift-swaps/${id}/approve`, payload).pipe(
      catchError(() =>
        this.getShiftSwaps().pipe(
          map(items => {
            const current = items.find(item => item.id === id) ?? this.fallbackShiftSwaps[0];
            return {
              ...current,
              status: 'Approved' as const,
              approverName: payload.approverName,
              managerNote: payload.note,
              approvedAt: new Date().toISOString()
            };
          })
        )
      )
    );
  }

  private buildFallbackAudit(entityId: string): AuditTrailEntry[] {
    return [
      {
        id: crypto.randomUUID(),
        entityType: 'shiftSwap',
        entityId,
        eventType: 'shift_swap_requested',
        summary: 'Employee requested a coverage trade through the Angular UI.',
        actor: 'employee',
        occurredAt: new Date(Date.now() - 1000 * 60 * 40).toISOString(),
        metadata: {}
      },
      {
        id: crypto.randomUUID(),
        entityType: 'shiftSwap',
        entityId,
        eventType: 'shift_swap_requested_processed',
        summary: 'Worker processed the queued shift swap event and persisted an audit record.',
        actor: 'worker',
        occurredAt: new Date(Date.now() - 1000 * 60 * 15).toISOString(),
        metadata: {}
      }
    ];
  }
}
