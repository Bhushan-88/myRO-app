import { DatePipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { MockDataService } from '../../../core/services/mock-data.service';
import { MystayroApiService } from '../../../core/services/mystayro-api.service';
import { KpiCardComponent } from '../../../shared/components/kpi-card/kpi-card.component';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UserRole } from '../../../core/models/user-role';

@Component({
  selector: 'app-overview',
  standalone: true,
  imports: [PageHeaderComponent, KpiCardComponent, RouterLink, DatePipe],
  template: `
    <app-page-header [title]="title()" [subtitle]="subtitle()" />
    @if (loadError()) {
      <div class="alert alert--error">{{ loadError() }}</div>
    }
    <div class="kpi-grid">
      @for (kpi of kpis(); track kpi.label) {
        <app-kpi-card [label]="kpi.label" [value]="kpi.value" [hint]="kpi.hint" />
      }
    </div>

    @if (showDigest()) {
      <section class="digest">
        <h2>MYR-412 — quick links</h2>
        <ul class="links">
          <li><a routerLink="reports">Operational reports</a></li>
          <li><a routerLink="revenue">Revenue</a></li>
          <li><a routerLink="renewals">Renewals</a></li>
          <li><a routerLink="tickets">Service tickets</a></li>
          <li><a routerLink="audit">Audit &amp; activity</a></li>
        </ul>
      </section>
    }

    @if (recentActivity().length) {
      <section class="digest">
        <h2>Recent activity</h2>
        <ul class="activity">
          @for (e of recentActivity(); track e.occurredAtUtc + e.summary) {
            <li>
              <span class="ts">{{ e.occurredAtUtc | date: 'short' }}</span>
              <span class="cat">{{ e.category }}</span>
              {{ e.summary }}
            </li>
          }
        </ul>
        @if (isAdmin()) {
          <a routerLink="audit">View all</a>
        }
      </section>
    }
  `,
  styles: [
    `
      .digest {
        margin-top: var(--space-6);
        max-width: 720px;
      }
      .links {
        display: flex;
        flex-wrap: wrap;
        gap: var(--space-3);
        list-style: none;
        padding: 0;
      }
      .activity {
        list-style: none;
        padding: 0;
        font-size: var(--font-size-sm);
      }
      .activity li {
        margin-bottom: var(--space-2);
        border-bottom: 1px solid var(--color-border);
        padding-bottom: var(--space-2);
      }
      .ts {
        color: var(--color-text-muted);
        margin-right: var(--space-2);
      }
      .cat {
        font-weight: 600;
        margin-right: var(--space-2);
      }
    `,
  ],
})
export class OverviewComponent implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly data = inject(MockDataService);
  private readonly api = inject(MystayroApiService);

  readonly kpis = signal<{ label: string; value: string; hint: string }[]>([]);
  readonly loadError = signal<string | null>(null);
  readonly recentActivity = signal<
    { occurredAtUtc: string; category: string; summary: string }[]
  >([]);

  readonly title = signal('Dashboard');
  readonly subtitle = signal('Loading KPIs from API…');

  readonly isAdmin = computed(() => this.auth.user()?.role === 'admin');
  readonly showDigest = computed(() => this.isAdmin());

  ngOnInit(): void {
    const role = this.auth.user()?.role ?? 'admin';
    const labels: Record<UserRole, string> = {
      admin: 'Admin overview',
      owner: 'Owner dashboard',
      tenant: 'Welcome back',
      vtp: 'VTP overview',
      society: 'Society overview',
    };
    this.title.set(labels[role]);
    this.api.getDashboardKpis().subscribe({
      next: (res) => {
        this.kpis.set(res.kpis);
        this.subtitle.set('MYR-412 — live KPIs from MyStayRo API.');
      },
      error: () => {
        this.kpis.set(this.data.kpis[role]);
        this.subtitle.set('API unavailable — showing fallback mock KPIs.');
        this.loadError.set('Could not reach the API. Start the backend on port 5091.');
      },
    });

    if (this.isAdmin()) {
      this.api.getAuditActivity(8).subscribe({
        next: (events) => this.recentActivity.set(events),
      });
    }
  }
}