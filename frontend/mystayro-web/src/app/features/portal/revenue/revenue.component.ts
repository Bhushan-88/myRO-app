import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { AuthService } from '../../../core/services/auth.service';
import {
  ApiRevenueReportDto,
  MystayroApiService,
} from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-revenue',
  standalone: true,
  imports: [PageHeaderComponent, CurrencyPipe, DatePipe],
  template: `
    <app-page-header
      title="Facilitation fee &amp; revenue split"
      [subtitle]="subtitle()"
    />

    @if (loading()) {
      <p>Loading revenue report…</p>
    } @else if (error()) {
      <p class="alert alert--error">{{ error() }}</p>
    } @else if (report()) {
      @let r = report()!;
      @let s = r.summary;
      <div class="kpis">
        <article>
          <span class="kpi-label">Active tenancies</span>
          <strong>{{ s.activeTenancyCount }}</strong>
        </article>
        <article>
          <span class="kpi-label">Occupied units</span>
          <strong>{{ s.occupiedUnitCount }}</strong>
        </article>
        @if (showFullTotals()) {
          <article>
            <span class="kpi-label">Total fee basis (1 mo rent)</span>
            <strong>{{ s.totalFacilitationFee | currency: 'INR':'symbol':'1.0-0' }}</strong>
          </article>
        }
        @if (showMyStayRo()) {
          <article>
            <span class="kpi-label">MyStayRo share</span>
            <strong>{{ s.myStayRoShare | currency: 'INR':'symbol':'1.0-0' }}</strong>
          </article>
        }
        @if (showVtp()) {
          <article>
            <span class="kpi-label">VTP share</span>
            <strong>{{ s.vtpShare | currency: 'INR':'symbol':'1.0-0' }}</strong>
          </article>
        }
        @if (showSociety()) {
          <article>
            <span class="kpi-label">Society share</span>
            <strong>{{ s.societyShare | currency: 'INR':'symbol':'1.0-0' }}</strong>
          </article>
        }
      </div>

      <section class="rules">
        <h2>Allocation rules (REV-002)</h2>
        <div class="split">
          <div>
            <h3>Before society formation</h3>
            <ul>
              <li>MyStayRo — 60%</li>
              <li>VTP Group — 40%</li>
              <li>Society — 0%</li>
            </ul>
          </div>
          <div>
            <h3>After society formation</h3>
            <ul>
              <li>MyStayRo — 60%</li>
              <li>VTP Group — 20%</li>
              <li>Society — 20%</li>
            </ul>
          </div>
        </div>
      </section>

      @if (r.byProject.length) {
        <section>
          <h2>By project</h2>
          <table class="table">
            <thead>
              <tr>
                <th>Project</th>
                <th>Society</th>
                <th>Tenancies</th>
                @if (showFullTotals()) {
                  <th>Fee basis</th>
                }
                @if (showMyStayRo()) {
                  <th>MyStayRo</th>
                }
                @if (showVtp()) {
                  <th>VTP</th>
                }
                @if (showSociety()) {
                  <th>Society</th>
                }
              </tr>
            </thead>
            <tbody>
              @for (p of r.byProject; track p.projectId) {
                <tr>
                  <td>{{ p.projectName }}</td>
                  <td>
                    @if (p.societyFormed) {
                      Formed
                      @if (p.societyFormedEffectiveDate) {
                        <span class="muted">({{ p.societyFormedEffectiveDate | date }})</span>
                      }
                    } @else {
                      Not formed
                    }
                  </td>
                  <td>{{ p.activeTenancies }}</td>
                  @if (showFullTotals()) {
                    <td>{{ p.totalFee | currency: 'INR':'symbol':'1.0-0' }}</td>
                  }
                  @if (showMyStayRo()) {
                    <td>{{ p.myStayRoShare | currency: 'INR':'symbol':'1.0-0' }}</td>
                  }
                  @if (showVtp()) {
                    <td>{{ p.vtpShare | currency: 'INR':'symbol':'1.0-0' }}</td>
                  }
                  @if (showSociety()) {
                    <td>{{ p.societyShare | currency: 'INR':'symbol':'1.0-0' }}</td>
                  }
                </tr>
              }
            </tbody>
          </table>
        </section>
      } @else {
        <p class="empty">No active tenancies yet — close an enquiry as <strong>Closed — Successful</strong> to accrue facilitation fees.</p>
      }

      @if (r.lines.length) {
        <section>
          <h2>Line items</h2>
          <table class="table">
            <thead>
              <tr>
                <th>Property</th>
                <th>Split</th>
                <th>Fee basis</th>
                @if (showMyStayRo()) {
                  <th>MyStayRo</th>
                }
                @if (showVtp()) {
                  <th>VTP</th>
                }
                @if (showSociety()) {
                  <th>Society</th>
                }
              </tr>
            </thead>
            <tbody>
              @for (line of r.lines; track line.tenancyId) {
                <tr>
                  <td>{{ line.projectName }} — {{ line.propertyLabel }}</td>
                  <td>{{ line.splitMode === 'PostSociety' ? '60/20/20' : '60/40' }}</td>
                  <td>{{ line.feeBasis | currency: 'INR':'symbol':'1.0-0' }}</td>
                  @if (showMyStayRo()) {
                    <td>{{ line.myStayRoShare | currency: 'INR':'symbol':'1.0-0' }}</td>
                  }
                  @if (showVtp()) {
                    <td>{{ line.vtpShare | currency: 'INR':'symbol':'1.0-0' }}</td>
                  }
                  @if (showSociety()) {
                    <td>{{ line.societyShare | currency: 'INR':'symbol':'1.0-0' }}</td>
                  }
                </tr>
              }
            </tbody>
          </table>
        </section>
      }

      <p class="note">Payment collection, tax, and settlement integrations are out of scope until approved (spec §4.2).</p>
    }
  `,
  styles: [
    `
      .kpis {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(160px, 1fr));
        gap: var(--space-3);
        margin-bottom: var(--space-5);
      }
      .kpis article {
        background: var(--color-surface);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-3);
      }
      .kpi-label {
        display: block;
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      .rules {
        margin-bottom: var(--space-5);
      }
      .split {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
        gap: var(--space-4);
      }
      .split > div {
        background: var(--color-surface);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-4);
      }
      .split ul {
        margin: 0;
        padding-left: 1.25rem;
      }
      .table {
        width: 100%;
        border-collapse: collapse;
        font-size: var(--font-size-sm);
        margin-bottom: var(--space-4);
      }
      .table th,
      .table td {
        border: 1px solid var(--color-border);
        padding: var(--space-2) var(--space-3);
        text-align: left;
      }
      .muted {
        color: var(--color-text-muted);
      }
      .empty {
        max-width: 520px;
        color: var(--color-text-muted);
      }
      .note {
        font-size: var(--font-size-sm);
        margin-top: var(--space-4);
      }
    `,
  ],
})
export class RevenueComponent implements OnInit {
  private readonly api = inject(MystayroApiService);
  private readonly auth = inject(AuthService);

  readonly report = signal<ApiRevenueReportDto | null>(null);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  readonly role = computed(() => this.auth.user()?.role ?? 'admin');

  readonly subtitle = computed(() => {
    const id = this.role() === 'admin' ? 'MYR-354' : this.role() === 'vtp' ? 'MYR-355' : 'MYR-355';
    return `${id} — live allocation from active tenancies (fee = 1 month agreed rent).`;
  });

  readonly showFullTotals = computed(() => this.role() === 'admin');
  readonly showMyStayRo = computed(() => this.role() === 'admin');
  readonly showVtp = computed(() => this.role() === 'admin' || this.role() === 'vtp');
  readonly showSociety = computed(() => this.role() === 'admin' || this.role() === 'society');
  ngOnInit(): void {
    this.api.getRevenueReport().subscribe({
      next: (r) => {
        this.report.set(r);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load revenue report.');
        this.loading.set(false);
      },
    });
  }
}