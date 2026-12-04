import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MystayroApiService, ApiOwnerConsentDto } from '../../../core/services/mystayro-api.service';
import { DataTableComponent } from '../../../shared/components/data-table/data-table.component';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-admin-consent-queue',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, DataTableComponent, StatusBadgeComponent],
  template: `
    <app-page-header title="Owner consent queue" subtitle="MYR-124 / OWN-002 — onboarding and withdrawal requests." />

    <app-data-table [columns]="columns" [rows]="rows()" trackKey="id" />

  <ul class="queue">
      @for (item of items(); track item.id) {
        @if (item.status === 'WithdrawalRequested') {
          <li class="queue__item">
            <h3>{{ item.ownerName }} ({{ item.ownerEmail }})</h3>
            <app-status-badge [label]="item.status" tone="warning" />
            <textarea [(ngModel)]="remarks[item.id]" rows="2" placeholder="Admin remarks"></textarea>
            <div class="actions">
              <button type="button" class="btn-primary" style="width: auto" (click)="review(item.id, 'approve')">
                Approve withdrawal
              </button>
              <button type="button" class="btn-secondary" (click)="review(item.id, 'reject')">Keep active</button>
            </div>
          </li>
        }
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
        margin: var(--space-4) 0 0;
        padding: 0;
        display: flex;
        flex-direction: column;
        gap: var(--space-4);
      }
      .queue__item {
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-4);
        background: var(--color-surface);
      }
      .actions {
        display: flex;
        gap: var(--space-2);
        margin-top: var(--space-2);
      }
      textarea {
        width: 100%;
        margin-top: var(--space-2);
      }
    `,
  ],
})
export class AdminConsentQueueComponent implements OnInit {
  private readonly api = inject(MystayroApiService);

  readonly columns = [
    { key: 'owner', header: 'Owner' },
    { key: 'email', header: 'Email' },
    { key: 'status', header: 'Status' },
    { key: 'version', header: 'Version' },
    { key: 'consented', header: 'Consented' },
  ];

  readonly items = signal<ApiOwnerConsentDto[]>([]);
  readonly rows = signal<Record<string, string | number>[]>([]);
  readonly message = signal<string | null>(null);
  readonly loadError = signal<string | null>(null);
  remarks: Record<string, string> = {};

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.api.getAdminConsentQueue().subscribe({
      next: (list) => {
        this.items.set(list);
        this.rows.set(
          list.map((c) => ({
            id: c.id.slice(0, 8),
            owner: c.ownerName,
            email: c.ownerEmail,
            status: c.status,
            version: c.consentVersion,
            consented: c.consentedAtUtc?.slice(0, 10) ?? '—',
          }))
        );
      },
      error: () => this.loadError.set('Admin sign-in required; API on port 5091.'),
    });
  }

  review(id: string, decision: 'approve' | 'reject'): void {
    this.api.reviewConsent(id, decision, this.remarks[id]).subscribe({
      next: () => {
        this.message.set(decision === 'approve' ? 'Withdrawal approved.' : 'Consent remains active.');
        this.load();
      },
      error: () => this.loadError.set('Review failed.'),
    });
  }
}