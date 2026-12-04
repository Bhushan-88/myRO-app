import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MystayroApiService, ApiEnquiryDto } from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-admin-police-verification',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, RouterLink],
  template: `
    <app-page-header title="Police verification" subtitle="MYR-130 / LEASE-004 — manual status per enquiry (no ext. API)." />
    <ul class="list">
      @for (e of items(); track e.id) {
        <li class="item">
          <a [routerLink]="['/admin/enquiries/detail', e.id]">{{ e.propertyLabel }}</a>
          <p>{{ e.tenantName }} · {{ e.status }}</p>
          <div class="form-field">
            <label [for]="'pv-' + e.id">Status</label>
            <select [id]="'pv-' + e.id" [(ngModel)]="statusById[e.id]" (ngModelChange)="save(e.id)">
              @for (s of statuses(); track s) {
                <option [value]="s">{{ s }}</option>
              }
            </select>
          </div>
        </li>
      }
    </ul>
    @if (items().length === 0) {
      <p class="empty">No enquiries in documentation or agreement stage.</p>
    }
  `,
  styles: [
    `
      .list {
        list-style: none;
        padding: 0;
        max-width: 560px;
      }
      .item {
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-4);
        margin-bottom: var(--space-3);
      }
      .empty {
        color: var(--color-text-muted);
      }
    `,
  ],
})
export class AdminPoliceVerificationComponent implements OnInit {
  private readonly api = inject(MystayroApiService);

  readonly items = signal<ApiEnquiryDto[]>([]);
  readonly statuses = signal<string[]>([]);
  statusById: Record<string, string> = {};

  ngOnInit(): void {
    this.api.getPoliceVerificationStatuses().subscribe({ next: (s) => this.statuses.set(s) });
    this.api.getPoliceVerificationQueue().subscribe({
      next: (list) => {
        this.items.set(list);
        for (const e of list) {
          this.statusById[e.id] = e.policeVerificationStatus ?? 'Pending';
        }
      },
    });
  }

  save(id: string): void {
    const e = this.items().find((x) => x.id === id);
    if (!e) {
      return;
    }
    this.api.updateEnquiryStatus(id, e.status, undefined, undefined, this.statusById[id]).subscribe();
  }
}