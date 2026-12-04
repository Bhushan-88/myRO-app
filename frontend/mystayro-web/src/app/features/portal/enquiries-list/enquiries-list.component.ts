import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MockDataService } from '../../../core/services/mock-data.service';
import { MystayroApiService, ApiEnquiryDto } from '../../../core/services/mystayro-api.service';
import { AuthService } from '../../../core/services/auth.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-enquiries-list',
  standalone: true,
  imports: [PageHeaderComponent, StatusBadgeComponent, RouterLink],
  template: `
    <app-page-header title="Enquiries &amp; leads" [subtitle]="subtitle()" />
    @if (items().length === 0) {
      <p class="empty">No enquiries yet.</p>
    }
    <ul class="list">
      @for (e of items(); track e.id) {
        <li class="list__item">
          <div>
            <a [routerLink]="['detail', e.id]" class="title">{{ e.propertyLabel }}</a>
            <p>
              {{ e.tenantName }} · {{ e.createdAt.slice(0, 10) }}
              @if (e.assignedAdminName) {
                · {{ e.assignedAdminName }}
              }
            </p>
            <p class="meta">Listing: {{ e.listingStatus }}</p>
            <app-status-badge [label]="e.status" tone="info" />
          </div>
        </li>
      }
    </ul>
  `,
  styles: [
    `
      .list {
        list-style: none;
        margin: 0;
        padding: 0;
        display: flex;
        flex-direction: column;
        gap: var(--space-3);
      }
      .list__item {
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-4);
        background: var(--color-surface);
      }
      .title {
        font-weight: 600;
        color: var(--color-primary);
      }
      .empty {
        color: var(--color-text-muted);
      }
      .meta {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
        margin: var(--space-1) 0;
      }
    `,
  ],
})
export class EnquiriesListComponent implements OnInit {
  private readonly data = inject(MockDataService);
  private readonly api = inject(MystayroApiService);
  private readonly auth = inject(AuthService);

  readonly items = signal<ApiEnquiryDto[]>([]);
  readonly subtitle = signal('Loading…');

  ngOnInit(): void {
    this.api.getEnquiries().subscribe({
      next: (list) => {
        this.items.set(list);
        const role = this.auth.user()?.role;
        this.subtitle.set(
          role === 'admin'
            ? 'MYR-008 — open a lead to update status and remarks.'
            : role === 'owner'
              ? 'Owner visibility on enquiries (approval deferred).'
              : 'TEN-005 — your enquiries.'
        );
      },
      error: () => {
        this.items.set(
          this.data.enquiries.map((e) => ({
            id: e.id,
            propertyId: '',
            propertyLabel: e.propertyLabel,
            tenantName: e.tenantName,
            status: e.status,
            createdAt: e.createdAt,
            listingStatus: '—',
          }))
        );
        this.subtitle.set('Fallback mock enquiries.');
      },
    });
  }
}