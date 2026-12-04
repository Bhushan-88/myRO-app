import { DatePipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import {
  ApiOperationalReportDto,
  MystayroApiService,
} from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-operational-reports',
  standalone: true,
  imports: [PageHeaderComponent, DatePipe],
  template: `
    <app-page-header [title]="title()" [subtitle]="subtitle()" />

    @if (loading()) {
      <p>Loading report…</p>
    } @else if (error()) {
      <p class="alert alert--error">{{ error() }}</p>
    } @else if (report()) {
      @let r = report()!;
      <p class="meta">Snapshot {{ r.generatedAtUtc | date: 'medium' }}</p>

      @if (emphasizeService()) {
        <section>
          <h2>Resident services</h2>
          <p>
            <strong>{{ r.service.openTickets }}</strong> open tickets · {{ r.service.totalTickets }} total
          </p>
          <table class="table">
            <thead>
              <tr>
                <th>Status</th>
                <th>Count</th>
              </tr>
            </thead>
            <tbody>
              @for (row of r.service.byStatus; track row.label) {
                <tr>
                  <td>{{ row.label }}</td>
                  <td>{{ row.count }}</td>
                </tr>
              }
            </tbody>
          </table>
        </section>
      }

      <section>
        <h2>Inventory</h2>
        <p>{{ r.inventory.totalUnits }} units across projects</p>
        <table class="table">
          <thead>
            <tr>
              <th>Listing status</th>
              <th>Count</th>
            </tr>
          </thead>
          <tbody>
            @for (row of r.inventory.byListingStatus; track row.label) {
              <tr>
                <td>{{ row.label }}</td>
                <td>{{ row.count }}</td>
              </tr>
            }
          </tbody>
        </table>
        @if (r.inventory.byProject.length) {
          <h3>By project</h3>
          <table class="table">
            <thead>
              <tr>
                <th>Project</th>
                <th>Total</th>
                <th>Available</th>
                <th>Occupied</th>
                <th>In verification</th>
              </tr>
            </thead>
            <tbody>
              @for (p of r.inventory.byProject; track p.projectId) {
                <tr>
                  <td>{{ p.projectName }}</td>
                  <td>{{ p.totalUnits }}</td>
                  <td>{{ p.available }}</td>
                  <td>{{ p.occupied }}</td>
                  <td>{{ p.inVerification }}</td>
                </tr>
              }
            </tbody>
          </table>
        }
      </section>

      <section>
        <h2>Leasing pipeline</h2>
        <div class="kpis">
          <article><span class="lbl">Open enquiries</span><strong>{{ r.leasing.openEnquiries }}</strong></article>
          <article><span class="lbl">Closed successful</span><strong>{{ r.leasing.closedSuccessful }}</strong></article>
          <article><span class="lbl">Active tenancies</span><strong>{{ r.leasing.activeTenancies }}</strong></article>
        </div>
        <table class="table">
          <thead>
            <tr>
              <th>Enquiry status</th>
              <th>Count</th>
            </tr>
          </thead>
          <tbody>
            @for (row of r.leasing.enquiriesByStatus; track row.label) {
              <tr>
                <td>{{ row.label }}</td>
                <td>{{ row.count }}</td>
              </tr>
            }
          </tbody>
        </table>
      </section>

      @if (showWorkflow()) {
        <section>
          <h2>Operational workflow</h2>
          <ul class="wf">
            <li>Pending verification: {{ r.workflow.pendingVerification }}</li>
            @if (showAdminWorkflow()) {
              <li>Documents pending review: {{ r.workflow.documentsPendingReview }}</li>
              <li>Police verification pending: {{ r.workflow.policeVerificationPending }}</li>
            }
            <li>Open service tickets: {{ r.workflow.openServiceTickets }}</li>
            <li>Renewals due (90d): {{ r.workflow.renewalsDueWithin90Days }}</li>
          </ul>
        </section>
      }

      @if (!emphasizeService() && r.service.totalTickets) {
        <section>
          <h2>Service tickets</h2>
          <table class="table">
            <thead>
              <tr>
                <th>Status</th>
                <th>Count</th>
              </tr>
            </thead>
            <tbody>
              @for (row of r.service.byStatus; track row.label) {
                <tr>
                  <td>{{ row.label }}</td>
                  <td>{{ row.count }}</td>
                </tr>
              }
            </tbody>
          </table>
        </section>
      }
    }
  `,
  styles: [
    `
      .meta {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      section {
        margin-bottom: var(--space-5);
      }
      .kpis {
        display: flex;
        gap: var(--space-4);
        flex-wrap: wrap;
        margin-bottom: var(--space-3);
      }
      .kpis article {
        padding: var(--space-3);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        min-width: 120px;
      }
      .lbl {
        display: block;
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      .table {
        width: 100%;
        border-collapse: collapse;
        font-size: var(--font-size-sm);
      }
      .table th,
      .table td {
        border: 1px solid var(--color-border);
        padding: var(--space-2) var(--space-3);
        text-align: left;
      }
      .wf {
        margin: 0;
        padding-left: 1.25rem;
      }
    `,
  ],
})
export class OperationalReportsComponent implements OnInit {
  private readonly api = inject(MystayroApiService);
  private readonly auth = inject(AuthService);
  private readonly route = inject(ActivatedRoute);

  readonly emphasizeService = signal(false);

  readonly report = signal<ApiOperationalReportDto | null>(null);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  readonly role = computed(() => this.auth.user()?.role ?? 'admin');
  readonly showWorkflow = computed(() => true);
  readonly showAdminWorkflow = computed(() => this.role() === 'admin');

  readonly title = computed(() => {
    if (this.emphasizeService()) {
      return 'Resident service experience';
    }
    const r = this.role();
    if (r === 'admin') {
      return 'Operational reports';
    }
    if (r === 'vtp') {
      return 'Service & operations summary';
    }
    return 'Society reports';
  });

  readonly subtitle = computed(() => {
    const ids =
      this.role() === 'admin'
        ? 'MYR-356 / RPT-002'
        : this.role() === 'vtp'
          ? 'MYR-162 / RPT-001'
          : 'MYR-165 / RPT-003';
    return `${ids} — inventory, leasing and workflow counts from live data.`;
  });

  ngOnInit(): void {
    this.emphasizeService.set(this.route.snapshot.data['emphasizeService'] === true);
    this.api.getOperationalReport().subscribe({
      next: (r) => {
        this.report.set(r);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load operational report.');
        this.loading.set(false);
      },
    });
  }
}