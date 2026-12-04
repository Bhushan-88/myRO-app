import { DecimalPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import {
  ApiPropertyDiscoveryDetailDto,
  MystayroApiService,
} from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-tenant-property-detail',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, StatusBadgeComponent, RouterLink, DecimalPipe],
  template: `
    <app-page-header title="Property details" subtitle="MYR-407 / TEN-003 — verified listing before enquiry." />

    @if (loadError()) {
      <p class="alert alert--error">{{ loadError() }}</p>
    } @else if (property()) {
      <section class="panel">
        <h2>{{ property()!.projectName }}</h2>
        <p class="muted">{{ property()!.projectCity }}</p>
        <p>
          {{ property()!.building }}
          @if (property()!.buildingWing) {
            · Wing {{ property()!.buildingWing }}
          }
          · {{ property()!.unit }}
        </p>
        <app-status-badge [label]="property()!.status" tone="success" />
        <dl class="specs">
          <div><dt>Configuration</dt><dd>{{ property()!.type }}</dd></div>
          <div><dt>Size</dt><dd>{{ property()!.sizeSqFt }} sq.ft</dd></div>
          <div><dt>Furnishing</dt><dd>{{ property()!.furnishing }}</dd></div>
          <div><dt>Monthly rent</dt><dd>₹{{ property()!.rent | number }}</dd></div>
        </dl>
      </section>

      @if (auth.isLoggedIn() && auth.user()?.role === 'tenant') {
        <section class="panel">
          <h2>Submit enquiry (TEN-004)</h2>
          @if (enquiryError()) {
            <p class="alert alert--error">{{ enquiryError() }}</p>
          }
          @if (enquiryOk()) {
            <p class="alert alert--info">Enquiry submitted — listing status updates to Enquiry Received.</p>
            <a routerLink="/tenant/enquiries">View my enquiries</a>
          } @else {
            <form (ngSubmit)="submitEnquiry()">
              <div class="form-field">
                <label for="message">Message</label>
                <textarea id="message" rows="4" [(ngModel)]="message" name="message"></textarea>
              </div>
              <button type="submit" class="btn-primary" style="width: auto" [disabled]="saving()">
                {{ saving() ? 'Submitting…' : 'Submit enquiry' }}
              </button>
            </form>
          }
        </section>
      } @else {
        <p class="hint">
          <a routerLink="/login">Sign in as a tenant</a> to submit an enquiry for this property.
        </p>
      }
    }

    <p><a routerLink="/tenant/discover">← Discover</a></p>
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
      .specs {
        margin: var(--space-4) 0 0;
        display: grid;
        gap: var(--space-2);
      }
      .specs div {
        display: flex;
        gap: var(--space-3);
        font-size: var(--font-size-sm);
      }
      dt {
        font-weight: 600;
        min-width: 120px;
        color: var(--color-text-muted);
      }
      .muted,
      .hint {
        color: var(--color-text-muted);
        font-size: var(--font-size-sm);
      }
    `,
  ],
})
export class TenantPropertyDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(MystayroApiService);
  readonly auth = inject(AuthService);

  readonly property = signal<ApiPropertyDiscoveryDetailDto | null>(null);
  readonly loadError = signal<string | null>(null);
  readonly saving = signal(false);
  readonly enquiryOk = signal(false);
  readonly enquiryError = signal<string | null>(null);

  message = 'Interested in scheduling a visit.';

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.loadError.set('Missing property id.');
      return;
    }
    this.api.getDiscoveryProperty(id).subscribe({
      next: (p) => this.property.set(p),
      error: () => this.loadError.set('This listing is not available or was removed.'),
    });
  }

  submitEnquiry(): void {
    const p = this.property();
    if (!p) {
      return;
    }
    this.saving.set(true);
    this.enquiryError.set(null);
    this.api.createEnquiry(p.id, this.message).subscribe({
      next: () => {
        this.saving.set(false);
        this.enquiryOk.set(true);
      },
      error: (e) => {
        this.saving.set(false);
        this.enquiryError.set(e?.error?.message ?? 'Could not submit enquiry.');
      },
    });
  }
}