import { DatePipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import {
  ApiServiceTicketDto,
  MystayroApiService,
} from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-service-tickets',
  standalone: true,
  imports: [PageHeaderComponent, StatusBadgeComponent, FormsModule, DatePipe],
  template: `
    <app-page-header [title]="title()" [subtitle]="subtitle()" />

    @if (canCreate()) {
      <section class="form">
        <h2>Raise request</h2>
        <form (ngSubmit)="submit()">
          <label>
            Category
            <select [(ngModel)]="form.category" name="category" required>
              @for (c of categories(); track c) {
                <option [value]="c">{{ c }}</option>
              }
            </select>
          </label>
          <label>
            Subject
            <input [(ngModel)]="form.subject" name="subject" required />
          </label>
          <label>
            Description
            <textarea [(ngModel)]="form.description" name="description" rows="3"></textarea>
          </label>
          <button type="submit" class="btn-primary">Submit ticket</button>
        </form>
      </section>
    }

    @if (items().length === 0) {
      <p class="empty">No service tickets yet.</p>
    }
  <ul class="list">
      @for (t of items(); track t.id) {
        <li class="item">
          <div class="head">
            <strong>{{ t.subject }}</strong>
            <app-status-badge [label]="t.status" tone="info" />
          </div>
          <p>{{ t.category }} · {{ t.propertyLabel }} · {{ t.raisedByName }} ({{ t.raisedByRole }})</p>
          @if (t.description) {
            <p class="desc">{{ t.description }}</p>
          }
          <p class="meta">{{ t.createdAtUtc | date: 'medium' }}</p>
          @if (isAdmin()) {
            <div class="admin">
              <label>
                Status
                <select
                  [ngModel]="t.status"
                  (ngModelChange)="updateStatus(t.id, $event)"
                  [name]="'st' + t.id"
                >
                  @for (s of statuses(); track s) {
                    <option [value]="s">{{ s }}</option>
                  }
                </select>
              </label>
              <label>
                Remarks
                <input
                  [ngModel]="t.adminRemarks ?? ''"
                  (change)="updateRemarks(t.id, remarks[t.id])"
                  [(ngModel)]="remarks[t.id]"
                  [name]="'rm' + t.id"
                />
              </label>
            </div>
          } @else if (t.assignedAdminName) {
            <p class="meta">Assigned: {{ t.assignedAdminName }}</p>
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
      .form {
        max-width: 480px;
        margin-bottom: var(--space-5);
        padding: var(--space-4);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
      }
      label {
        display: block;
        margin-bottom: var(--space-3);
        font-size: var(--font-size-sm);
      }
      input,
      select,
      textarea {
        display: block;
        width: 100%;
        margin-top: var(--space-1);
      }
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
        align-items: flex-start;
      }
      .meta,
      .desc {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      .admin {
        margin-top: var(--space-3);
        display: grid;
        gap: var(--space-2);
      }
      .empty {
        color: var(--color-text-muted);
      }
    `,
  ],
})
export class ServiceTicketsComponent implements OnInit {
  private readonly api = inject(MystayroApiService);
  private readonly auth = inject(AuthService);

  readonly items = signal<ApiServiceTicketDto[]>([]);
  readonly categories = signal<string[]>([]);
  readonly statuses = signal<string[]>([]);
  readonly message = signal<string | null>(null);

  remarks: Record<string, string> = {};

  form = { category: 'Maintenance', subject: '', description: '' };

  readonly isAdmin = computed(() => this.auth.user()?.role === 'admin');
  readonly canCreate = computed(() => {
    const r = this.auth.user()?.role;
    return r === 'owner' || r === 'tenant';
  });

  readonly title = computed(() =>
    this.isAdmin() ? 'Service ticket queue' : 'Service requests'
  );
  readonly subtitle = computed(() =>
    this.isAdmin()
      ? 'MYR-341–342 / RENT-003 — assign and close resident tickets.'
      : 'MYR-148 / RENT-002 — raise maintenance or access requests.'
  );

  ngOnInit(): void {
    this.api.getServiceTicketCategories().subscribe({
      next: (c) => {
        this.categories.set(c);
        if (c.length) {
          this.form.category = c[0];
        }
      },
    });
    this.api.getServiceTicketStatuses().subscribe({ next: (s) => this.statuses.set(s) });
    this.load();
  }

  load(): void {
    this.api.getServiceTickets().subscribe({ next: (t) => this.items.set(t) });
  }

  submit(): void {
    this.api
      .createServiceTicket({
        category: this.form.category,
        subject: this.form.subject,
        description: this.form.description || undefined,
      })
      .subscribe({
        next: () => {
          this.message.set('Ticket submitted.');
          this.form.subject = '';
          this.form.description = '';
          this.load();
        },
      });
  }

  updateStatus(id: string, status: string): void {
    this.api.updateServiceTicket(id, { status }).subscribe({ next: () => this.load() });
  }

  updateRemarks(id: string, adminRemarks: string): void {
    this.api.updateServiceTicket(id, { adminRemarks }).subscribe({ next: () => this.load() });
  }
}