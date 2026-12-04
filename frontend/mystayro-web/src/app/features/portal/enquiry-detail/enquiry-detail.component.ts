import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import {
  ApiAdminUserDto,
  MystayroApiService,
  ApiEnquiryDetailDto,
} from '../../../core/services/mystayro-api.service';
import { AuthService } from '../../../core/services/auth.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-enquiry-detail',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, StatusBadgeComponent, RouterLink, DatePipe, DecimalPipe],
  template: `
    <app-page-header title="Enquiry detail" [subtitle]="subtitle()" />

    @if (loadError()) {
      <p class="alert alert--error">{{ loadError() }}</p>
    } @else if (enquiry()) {
      <section class="panel">
        <p><strong>Property:</strong> {{ enquiry()!.projectName }} — {{ enquiry()!.propertyLabel }}</p>
        <p><strong>Tenant:</strong> {{ enquiry()!.tenantName }}</p>
        <p><strong>Listed rent:</strong> ₹{{ enquiry()!.proposedRent | number }}</p>
        <p><strong>Listing status:</strong> {{ enquiry()!.listingStatus }} <span class="muted">(MYR-318)</span></p>
        @if (enquiry()!.assignedAdminName) {
          <p><strong>Assigned admin:</strong> {{ enquiry()!.assignedAdminName }}</p>
        }
        <app-status-badge [label]="enquiry()!.status" tone="info" />
        <p class="muted">Created {{ enquiry()!.createdAt | date: 'medium' }}</p>
        @if (enquiry()!.message) {
          <p><strong>Tenant message:</strong> {{ enquiry()!.message }}</p>
        }
        @if (enquiry()!.adminRemarks) {
          <p><strong>Admin notes:</strong> {{ enquiry()!.adminRemarks }}</p>
        }
        @if (enquiry()!.statusUpdatedAt) {
          <p class="muted">Status last updated {{ enquiry()!.statusUpdatedAt | date: 'medium' }}</p>
        }
        @if (enquiry()!.policeVerificationStatus) {
          <p><strong>Police verification:</strong> {{ enquiry()!.policeVerificationStatus }}</p>
        }
      </section>

      @if (isAdmin()) {
        <p>
          <a routerLink="/admin/documents">Document review queue</a>
          ·
          <a routerLink="/admin/tenancies">Tenancies</a>
        </p>
        <p class="muted">Closing as <strong>Closed — Successful</strong> activates tenancy (MYR-335) and keeps unit Occupied.</p>
        <section class="panel">
          <h2>Update lead (MYR-008 / MYR-325)</h2>
          @if (saveError()) {
            <p class="alert alert--error">{{ saveError() }}</p>
          }
          @if (saveOk()) {
            <p class="alert alert--info">Enquiry updated.</p>
          }
          <form class="form" (ngSubmit)="save()">
            <div class="form-field">
              <label for="status">Status</label>
              <select id="status" name="status" [(ngModel)]="status" required>
                @for (s of statuses(); track s) {
                  <option [value]="s">{{ s }}</option>
                }
              </select>
            </div>
            <div class="form-field">
              <label for="assignee">Assigned admin</label>
              <select id="assignee" name="assignee" [(ngModel)]="assignedAdminUserId">
                <option value="">Auto-assign me on save</option>
                @for (a of adminUsers(); track a.id) {
                  <option [value]="a.id">{{ a.fullName }} ({{ a.email }})</option>
                }
              </select>
            </div>
            <div class="form-field">
              <label for="remarks">Admin remarks</label>
              <textarea id="remarks" name="remarks" rows="3" [(ngModel)]="adminRemarks"></textarea>
            </div>
            <div class="form-field">
              <label for="police">Police verification</label>
              <select id="police" name="police" [(ngModel)]="policeStatus">
                @for (s of policeStatuses(); track s) {
                  <option [value]="s">{{ s }}</option>
                }
              </select>
            </div>
            <button type="submit" class="btn-primary" style="width: auto" [disabled]="saving()">
              {{ saving() ? 'Saving…' : 'Save' }}
            </button>
          </form>
        </section>
      }

      <p><a [routerLink]="listLink()">← Back to enquiries</a></p>
    }
  `,
  styles: [
    `
      .panel {
        background: var(--color-surface);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-5);
        margin-bottom: var(--space-4);
        max-width: 560px;
      }
      .form {
        max-width: 400px;
      }
      .muted {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
    `,
  ],
})
export class EnquiryDetailComponent implements OnInit {
  private readonly api = inject(MystayroApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly auth = inject(AuthService);

  readonly enquiry = signal<ApiEnquiryDetailDto | null>(null);
  readonly statuses = signal<string[]>([]);
  readonly loadError = signal<string | null>(null);
  readonly saveError = signal<string | null>(null);
  readonly saveOk = signal(false);
  readonly saving = signal(false);
  readonly adminUsers = signal<ApiAdminUserDto[]>([]);
  readonly policeStatuses = signal<string[]>([]);

  status = 'New';
  adminRemarks = '';
  assignedAdminUserId = '';
  policeStatus = 'Pending';

  readonly isAdmin = computed(() => this.auth.user()?.role === 'admin');
  readonly subtitle = computed(() =>
    this.isAdmin()
      ? 'MYR-325 — Admin assignment; MYR-318 syncs listing status with enquiry outcome.'
      : 'TEN-006 — view enquiry progress.'
  );

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.loadError.set('Missing enquiry id.');
      return;
    }
    this.api.getEnquiryStatuses().subscribe({ next: (s) => this.statuses.set(s) });
    this.api.getPoliceVerificationStatuses().subscribe({ next: (s) => this.policeStatuses.set(s) });
    if (this.isAdmin()) {
      this.api.getAdminUsers().subscribe({
        next: (users) => this.adminUsers.set(users.filter((u) => u.role === 'admin')),
      });
    }
    this.api.getEnquiry(id).subscribe({
      next: (e) => {
        this.enquiry.set(e);
        this.status = e.status;
        this.adminRemarks = e.adminRemarks ?? '';
        this.assignedAdminUserId = e.assignedAdminUserId ?? '';
        this.policeStatus = e.policeVerificationStatus ?? 'Pending';
      },
      error: () => this.loadError.set('Enquiry not found or access denied.'),
    });
  }

  save(): void {
    const id = this.enquiry()?.id;
    if (!id) {
      return;
    }
    this.saving.set(true);
    this.saveError.set(null);
    this.saveOk.set(false);
    this.api
      .updateEnquiryStatus(
        id,
        this.status,
        this.adminRemarks || undefined,
        this.assignedAdminUserId || undefined,
        this.policeStatus
      )
      .subscribe({
      next: (e) => {
        this.saving.set(false);
        this.enquiry.set(e);
        this.saveOk.set(true);
      },
      error: (err) => {
        this.saving.set(false);
        this.saveError.set(err?.error?.message ?? 'Update failed.');
      },
    });
  }

  listLink(): string {
    const role = this.auth.user()?.role ?? 'tenant';
    return `/${role}/enquiries`;
  }

}