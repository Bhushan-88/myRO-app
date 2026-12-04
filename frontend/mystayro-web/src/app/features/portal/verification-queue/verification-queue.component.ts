import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MystayroApiService, ApiPropertyDto } from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-verification-queue',
  standalone: true,
  imports: [PageHeaderComponent, StatusBadgeComponent, RouterLink],
  template: `
    <app-page-header title="Listing verification" subtitle="MYR-126 — open a listing for full review (PROP-008)." />
    @if (items().length === 0) {
      <p class="empty">No listings awaiting verification.</p>
    }
    <ul class="queue">
      @for (item of items(); track item.id) {
        <li class="queue__item">
          <div>
            <a [routerLink]="['/admin/verification', item.id]" class="title">
              {{ item.projectName }} — {{ item.building }} · {{ item.unit }}
            </a>
            <p>{{ item.type }} · ₹{{ item.rent }} · {{ item.furnishing }}</p>
            <app-status-badge [label]="item.status" tone="warning" />
          </div>
          <div class="actions">
            <a [routerLink]="['/admin/verification', item.id]" class="btn-primary" style="width: auto; text-decoration: none">
              Review
            </a>
          </div>
        </li>
      }
    </ul>
    @if (message()) {
      <p class="alert alert--info">{{ message() }}</p>
    }
    @if (loadError()) {
      <p class="alert alert--error">{{ loadError() }}</p>
    }
  `,
  styles: [
    `
      .queue {
        list-style: none;
        margin: 0;
        padding: 0;
        display: flex;
        flex-direction: column;
        gap: var(--space-4);
      }
      .queue__item {
        display: flex;
        flex-wrap: wrap;
        justify-content: space-between;
        gap: var(--space-4);
        padding: var(--space-4);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        background: var(--color-surface);
      }
      .actions {
        display: flex;
        flex-wrap: wrap;
        gap: var(--space-2);
        align-items: center;
      }
      .empty {
        color: var(--color-text-muted);
      }
      .title {
        font-weight: 600;
        color: var(--color-primary);
      }
    `,
  ],
})
export class VerificationQueueComponent implements OnInit {
  private readonly api = inject(MystayroApiService);

  readonly items = signal<ApiPropertyDto[]>([]);
  readonly message = signal<string | null>(null);
  readonly loadError = signal<string | null>(null);

  ngOnInit(): void {
    this.refresh();
  }

  refresh(): void {
    this.api.getVerificationQueue().subscribe({
      next: (list) => this.items.set(list),
      error: () =>
        this.loadError.set('Admin only — sign in as admin@mystayro.com with API on port 5091.'),
    });
  }

}