import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import {
  ApiRenewalQueueItemDto,
  MystayroApiService,
} from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-renewals',
  standalone: true,
  imports: [PageHeaderComponent, StatusBadgeComponent, FormsModule, DatePipe, DecimalPipe],
  template: `
    <app-page-header [title]="title()" [subtitle]="subtitle()" />

    @if (items().length === 0) {
      <p class="empty">No renewals in the 90-day window. Active tenancies ending within 90 days appear here.</p>
    }
    <ul class="list">
      @for (item of items(); track item.tenancyId) {
        <li class="item">
          <div class="head">
            <strong>{{ item.projectName }} — {{ item.tenancy.propertyLabel }}</strong>
            <app-status-badge [label]="item.milestoneDays + '-day milestone'" tone="warning" />
          </div>
          <p>
            {{ item.tenancy.tenantName }}
            @if (item.tenancy.ownerName) {
              · Owner: {{ item.tenancy.ownerName }}
            }
          </p>
          <p>
            Ends {{ item.tenancy.endDateUtc | date }} · {{ item.daysUntilEnd }} days left · ₹{{
              item.tenancy.agreedRent | number
            }}/mo
          </p>
          <app-status-badge [label]="'Outcome: ' + item.renewalOutcome" tone="info" />
          @if (item.renewalNotes) {
            <p class="meta">{{ item.renewalNotes }}</p>
          }

          @if (canRecordIntent()) {
            <div class="actions">
              <label>
                Record intent
                <select
                  [ngModel]="intent[item.tenancyId] ?? item.renewalOutcome"
                  (ngModelChange)="intent[item.tenancyId] = $event"
                  [name]="'out' + item.tenancyId"
                >
                  @for (o of outcomes(); track o) {
                    @if (isAdmin() || o !== 'Renewed') {
                      <option [value]="o">{{ o }}</option>
                    }
                  }
                </select>
              </label>
              <button type="button" class="btn-secondary" (click)="saveOutcome(item.tenancyId)">Save</button>
            </div>
          }

          @if (isAdmin()) {
            <button type="button" class="btn-primary" (click)="extendLease(item.tenancyId)">
              Extend lease (+11 mo)
            </button>
          }
        </li>
      }
    </ul>
    @if (message()) {
      <p class="alert alert--info">{{ message() }}</p>
    }
  `,
  styles: [
    `
      .list {
        list-style: none;
        padding: 0;
        max-width: 640px;
      }
      .item {
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-4);
        margin-bottom: var(--space-3);
      }
      .head {
        display: flex;
        justify-content: space-between;
        gap: var(--space-2);
      }
      .meta {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      .actions {
        display: flex;
        gap: var(--space-3);
        align-items: flex-end;
        margin-top: var(--space-3);
      }
      .empty {
        max-width: 520px;
        color: var(--color-text-muted);
      }
    `,
  ],
})
export class RenewalsComponent implements OnInit {
  private readonly api = inject(MystayroApiService);
  private readonly auth = inject(AuthService);

  readonly items = signal<ApiRenewalQueueItemDto[]>([]);
  readonly outcomes = signal<string[]>([]);
  readonly message = signal<string | null>(null);
  intent: Record<string, string> = {};

  readonly isAdmin = computed(() => this.auth.user()?.role === 'admin');
  readonly canRecordIntent = computed(() => {
    const r = this.auth.user()?.role;
    return r === 'admin' || r === 'owner' || r === 'tenant';
  });

  readonly title = computed(() => (this.isAdmin() ? 'Renewal queue' : 'Renewal alerts'));
  readonly subtitle = computed(() => 'MYR-134 / RENT-005 — 90 / 60 / 30-day milestones (in-app).');

  ngOnInit(): void {
    this.api.getRenewalOutcomes().subscribe({ next: (o) => this.outcomes.set(o) });
    this.load();
  }

  load(): void {
    this.api.getRenewalQueue().subscribe({ next: (q) => this.items.set(q) });
  }

  saveOutcome(tenancyId: string): void {
    const outcome = this.intent[tenancyId] ?? 'Pending';
    this.api.recordRenewalOutcome(tenancyId, outcome).subscribe({
      next: () => {
        this.message.set('Renewal outcome saved.');
        this.load();
      },
    });
  }

  extendLease(tenancyId: string): void {
    if (!confirm('Extend lease by 11 months and mark as Renewed?')) {
      return;
    }
    this.api.extendTenancy(tenancyId, { extensionMonths: 11 }).subscribe({
      next: () => {
        this.message.set('Lease extended.');
        this.load();
      },
    });
  }
}