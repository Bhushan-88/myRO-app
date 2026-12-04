import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { MystayroApiService, ApiTenancyDto } from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-tenancies-list',
  standalone: true,
  imports: [PageHeaderComponent, StatusBadgeComponent, RouterLink, DatePipe, DecimalPipe],
  template: `
    <app-page-header [title]="title()" [subtitle]="subtitle()" />

    @if (items().length === 0) {
      <p class="empty">No tenancies recorded yet. Admin closes an enquiry as <strong>Closed — Successful</strong> to activate.</p>
    }
    <ul class="list">
      @for (t of items(); track t.id) {
        <li class="item">
          <strong>{{ t.projectName }} — {{ t.propertyLabel }}</strong>
          <p>{{ t.tenantName }} @if (t.ownerName) { · Owner: {{ t.ownerName }} }</p>
          <p>₹{{ t.agreedRent | number }}/mo · {{ t.startDateUtc | date }} → {{ t.endDateUtc | date }}</p>
          <app-status-badge [label]="t.status" tone="success" />
          <app-status-badge [label]="'Agreement: ' + t.agreementStatus" tone="info" />
          @if (t.handoverCompletedAtUtc) {
            <p class="meta">Handover {{ t.handoverCompletedAtUtc | date: 'medium' }}</p>
          }
          @if (isAdmin() && t.status === 'Active') {
            <div class="actions">
              <button type="button" class="btn-secondary" (click)="endTenancy(t.id)">End tenancy</button>
            </div>
          }
          @if (t.enquiryId) {
            <a [routerLink]="[detailLink(), t.enquiryId]">Linked enquiry</a>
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
      .meta {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      .actions {
        margin-top: var(--space-2);
      }
      .empty {
        max-width: 520px;
        color: var(--color-text-muted);
      }
    `,
  ],
})
export class TenanciesListComponent implements OnInit {
  private readonly api = inject(MystayroApiService);
  private readonly auth = inject(AuthService);

  readonly items = signal<ApiTenancyDto[]>([]);
  readonly message = signal<string | null>(null);

  readonly isAdmin = computed(() => this.auth.user()?.role === 'admin');
  readonly title = computed(() =>
    this.isAdmin() ? 'Tenancies' : this.auth.user()?.role === 'tenant' ? 'Active tenancy' : 'Tenancy overview'
  );
  readonly subtitle = computed(() =>
    'MYR-335 / RENT-001 — created when admin closes enquiry as successful (handover simulated).'
  );

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.api.getTenancies().subscribe({ next: (t) => this.items.set(t) });
  }

  detailLink(): string {
    const role = this.auth.user()?.role ?? 'admin';
    return `/${role}/enquiries/detail`;
  }

  endTenancy(id: string): void {
    if (!confirm('End this tenancy and release the unit to Available?')) {
      return;
    }
    this.api.endTenancy(id).subscribe({
      next: () => {
        this.message.set('Tenancy ended; listing released if applicable.');
        this.load();
      },
    });
  }
}