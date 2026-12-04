import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  ApiTenantLeasingProgressDto,
  MystayroApiService,
} from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-tenant-leasing-progress',
  standalone: true,
  imports: [PageHeaderComponent, StatusBadgeComponent, RouterLink],
  template: `
    <app-page-header
      title="Leasing &amp; verification progress"
      subtitle="MYR-156 — live milestones for your enquiries (spec leasing flowchart)."
    />

    @if (loading()) {
      <p>Loading…</p>
    } @else if (items().length === 0) {
      <p class="empty">
        No enquiries yet.
        <a routerLink="/tenant/discover">Discover homes</a>
        to start.
      </p>
    } @else {
      @for (item of items(); track item.enquiryId) {
        <article class="card">
          <header>
            <strong>{{ item.propertyLabel }}</strong>
            <app-status-badge [label]="item.enquiryStatus" tone="info" />
          </header>
          <p class="meta">
            Documents: {{ item.documentsApproved }}/{{ item.documentsUploaded }} approved · Police:
            {{ item.policeVerificationStatus ?? '—' }}
            @if (item.hasActiveTenancy) {
              · <strong>Active tenancy</strong>
            }
          </p>
          <ol class="steps">
            @for (step of item.steps; track step.id) {
              <li [class]="'step step--' + step.state">
                <span class="dot"></span>
                {{ step.label }}
              </li>
            }
          </ol>
          <p>
            <a [routerLink]="['/tenant/enquiries/detail', item.enquiryId]">Enquiry detail</a>
            ·
            <a routerLink="/tenant/documents">Upload documents</a>
          </p>
        </article>
      }
    }
  `,
  styles: [
    `
      .empty {
        max-width: 480px;
        color: var(--color-text-muted);
      }
      .card {
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-4);
        margin-bottom: var(--space-4);
        max-width: 560px;
      }
      header {
        display: flex;
        justify-content: space-between;
        gap: var(--space-2);
        align-items: flex-start;
      }
      .meta {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      .steps {
        list-style: none;
        padding: 0;
        margin: var(--space-4) 0;
      }
      .step {
        display: flex;
        align-items: center;
        gap: var(--space-2);
        padding: var(--space-2) 0;
        color: var(--color-text-muted);
      }
      .step--done {
        color: var(--color-text);
      }
      .step--current {
        font-weight: 600;
        color: var(--color-text);
      }
      .dot {
        width: 10px;
        height: 10px;
        border-radius: 50%;
        border: 2px solid var(--color-border);
        flex-shrink: 0;
      }
      .step--done .dot {
        background: var(--color-success, #2e7d32);
        border-color: var(--color-success, #2e7d32);
      }
      .step--current .dot {
        border-color: var(--color-primary, #1565c0);
        box-shadow: 0 0 0 3px rgba(21, 101, 192, 0.2);
      }
    `,
  ],
})
export class TenantLeasingProgressComponent implements OnInit {
  private readonly api = inject(MystayroApiService);

  readonly items = signal<ApiTenantLeasingProgressDto[]>([]);
  readonly loading = signal(true);

  ngOnInit(): void {
    this.api.getTenantLeasingProgress().subscribe({
      next: (list) => {
        this.items.set(list);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }
}