import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiActivityEventDto, MystayroApiService } from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-admin-audit',
  standalone: true,
  imports: [PageHeaderComponent, StatusBadgeComponent, DatePipe, RouterLink],
  template: `
    <app-page-header
      title="Audit &amp; activity"
      subtitle="MYR-136 — recent operational events derived from enquiries, documents, tenancies, tickets, consent and listings."
    />

    @if (loading()) {
      <p>Loading activity…</p>
    } @else if (error()) {
      <p class="alert alert--error">{{ error() }}</p>
    } @else {
      <ul class="feed">
        @for (e of events(); track e.occurredAtUtc + e.summary) {
          <li class="row">
            <div class="when">{{ e.occurredAtUtc | date: 'medium' }}</div>
            <app-status-badge [label]="e.category" tone="info" />
            <p class="summary">{{ e.summary }}</p>
            @if (e.actorName) {
              <span class="actor">{{ e.actorName }}</span>
            }
          </li>
        }
      </ul>
      @if (events().length === 0) {
        <p class="empty">No activity recorded yet.</p>
      }
    }

    <p class="note">
      Immutable audit store (MYR-212) is deferred — this view is a read-only merge of entity timestamps.
      <a routerLink="/admin/reports">Operational reports</a>
    </p>
  `,
  styles: [
    `
      .feed {
        list-style: none;
        padding: 0;
        max-width: 720px;
      }
      .row {
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-3) var(--space-4);
        margin-bottom: var(--space-2);
      }
      .when {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      .summary {
        margin: var(--space-2) 0 0;
      }
      .actor {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      .empty,
      .note {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
        max-width: 640px;
      }
    `,
  ],
})
export class AdminAuditComponent implements OnInit {
  private readonly api = inject(MystayroApiService);

  readonly events = signal<ApiActivityEventDto[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.api.getAuditActivity(80).subscribe({
      next: (e) => {
        this.events.set(e);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load activity feed.');
        this.loading.set(false);
      },
    });
  }
}