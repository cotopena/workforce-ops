import { CommonModule } from '@angular/common';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { WorkforceOpsApiService } from './workforce-ops-api.service';
import {
  AuditTrailEntry,
  CreateShiftSwapRequest,
  DashboardSummary,
  ShiftCoverageIncident,
  ShiftSwapRequest
} from './models';

@Component({
  selector: 'app-root',
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  private readonly api = inject(WorkforceOpsApiService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly techStack = [
    'Angular',
    'ASP.NET Core',
    'C#',
    'PostgreSQL',
    'MongoDB',
    'RabbitMQ',
    'Grafana',
    'Prometheus'
  ];

  protected readonly summary = signal<DashboardSummary | null>(null);
  protected readonly incidents = signal<ShiftCoverageIncident[]>([]);
  protected readonly shiftSwaps = signal<ShiftSwapRequest[]>([]);
  protected readonly auditTimeline = signal<AuditTrailEntry[]>([]);
  protected readonly selectedShiftSwapId = signal<number | null>(null);
  protected readonly saving = signal(false);
  protected readonly banner = signal('Loading MVP data from API or local fallback...');

  protected readonly form: CreateShiftSwapRequest = {
    employeeName: 'Taylor Brooks',
    employeeId: 'W-1099',
    originalShift: '2026-03-23 Day Shift',
    requestedShift: '2026-03-24 Swing Shift',
    reason: 'Schedule trade requested for training recertification.'
  };

  constructor() {
    this.loadDashboard();
  }

  protected loadDashboard(): void {
    this.api.getSummary()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(summary => this.summary.set(summary));

    this.api.getIncidents()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(incidents => this.incidents.set(incidents));

    this.api.getShiftSwaps()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(shiftSwaps => {
        this.shiftSwaps.set(shiftSwaps);
        const firstSwap = shiftSwaps[0];
        if (firstSwap) {
          this.selectShiftSwap(firstSwap.id);
        }
        this.banner.set('MVP ready. API calls fall back to mock data if the backend is offline.');
      });
  }

  protected selectShiftSwap(shiftSwapId: number): void {
    this.selectedShiftSwapId.set(shiftSwapId);
    this.api.getAuditTrail('shiftSwap', shiftSwapId.toString())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(entries => this.auditTimeline.set(entries));
  }

  protected submitShiftSwap(): void {
    this.saving.set(true);
    this.api.createShiftSwap(this.form)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(created => {
        this.shiftSwaps.update(items => [created, ...items]);
        this.selectShiftSwap(created.id);
        this.saving.set(false);
        this.banner.set('Shift swap request created. In the full stack path, the API also publishes a RabbitMQ event.');
      });
  }

  protected approveShiftSwap(shiftSwap: ShiftSwapRequest): void {
    this.saving.set(true);
    this.api.approveShiftSwap(shiftSwap.id, {
      approverName: 'Avery Chen',
      note: 'Approved in MVP review queue because coverage remains inside threshold.'
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(updated => {
        this.shiftSwaps.update(items => items.map(item => item.id === updated.id ? updated : item));
        this.selectShiftSwap(updated.id);
        this.saving.set(false);
        this.banner.set('Approval processed. Worker service can consume the event and append MongoDB audit entries.');
      });
  }

  protected incidentTone(incident: ShiftCoverageIncident): string {
    return incident.severity.toLowerCase();
  }

  protected isSelectedShiftSwap(shiftSwap: ShiftSwapRequest): boolean {
    return this.selectedShiftSwapId() === shiftSwap.id;
  }
}
