import { DecimalPipe, DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import {
  ApiPropertyVerificationDetailDto,
  ApiRentBandLookupResult,
  MystayroApiService,
} from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-verification-detail',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, StatusBadgeComponent, RouterLink, DecimalPipe, DatePipe],
  template: `
    <app-page-header
      title="Verification review"
      subtitle="MYR-126 / MYR-317 / PROP-008 — full listing context before publish."
    />

    @if (loadError()) {
      <p class="alert alert--error">{{ loadError() }}</p>
    } @else if (item()) {
      <section class="panel">
        <p>
          <strong>{{ item()!.projectName }}</strong> · {{ item()!.building }} · {{ item()!.unit }}
        </p>
        <app-status-badge [label]="item()!.status" tone="warning" />
        <dl class="specs">
          <div><dt>Unit type</dt><dd>{{ item()!.type }}</dd></div>
          <div><dt>Size</dt><dd>{{ item()!.sizeSqFt }} sq.ft</dd></div>
          <div><dt>Furnishing</dt><dd>{{ item()!.furnishing }}</dd></div>
          <div><dt>Proposed rent</dt><dd>₹{{ item()!.rent | number }}</dd></div>
          <div><dt>Last updated</dt><dd>{{ item()!.updatedAtUtc | date: 'medium' }}</dd></div>
        </dl>
        @if (rentBand()) {
          <p class="hint">{{ rentBandLine() }}</p>
        }
      </section>

      <section class="panel">
        <h2>Owner</h2>
        <p>{{ item()!.ownerName ?? '—' }} · {{ item()!.ownerEmail ?? '—' }}</p>
        <app-status-badge
          [label]="item()!.ownerHasActiveConsent ? 'Active consent' : 'No active consent'"
          [tone]="item()!.ownerHasActiveConsent ? 'success' : 'danger'"
        />
        @if (!item()!.ownerHasActiveConsent) {
          <p class="hint">Approve is blocked until owner consent is Active (MYR-006).</p>
        }
      </section>

      @if (item()!.verificationRemarks) {
        <section class="panel">
          <h2>Previous remarks</h2>
          <p>{{ item()!.verificationRemarks }}</p>
        </section>
      }

      @if (canDecide()) {
        <section class="panel">
          <h2>Decision</h2>
          @if (actionError()) {
            <p class="alert alert--error">{{ actionError() }}</p>
          }
          @if (message()) {
            <p class="alert alert--info">{{ message() }}</p>
          }
          <div class="form-field">
            <label for="remarks">Remarks (required for request changes)</label>
            <textarea id="remarks" rows="3" [(ngModel)]="remarks"></textarea>
          </div>
          <div class="actions">
            <button
              type="button"
              class="btn-primary"
              style="width: auto"
              [disabled]="acting() || !item()!.ownerHasActiveConsent"
              (click)="decide('approve')"
            >
              Approve &amp; publish
            </button>
            <button type="button" class="btn-secondary" [disabled]="acting()" (click)="decide('reject')">
              Request changes
            </button>
          </div>
        </section>
      } @else {
        <p class="hint">This listing is no longer in the verification queue.</p>
      }
    }

    <p><a routerLink="/admin/verification">← Verification queue</a></p>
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
        display: grid;
        gap: var(--space-2);
        margin: var(--space-4) 0 0;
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
      .actions {
        display: flex;
        flex-wrap: wrap;
        gap: var(--space-2);
        margin-top: var(--space-3);
      }
      .hint {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
    `,
  ],
})
export class VerificationDetailComponent implements OnInit {
  private readonly api = inject(MystayroApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly item = signal<ApiPropertyVerificationDetailDto | null>(null);
  readonly rentBand = signal<ApiRentBandLookupResult | null>(null);
  readonly loadError = signal<string | null>(null);
  readonly actionError = signal<string | null>(null);
  readonly message = signal<string | null>(null);
  readonly acting = signal(false);

  remarks = '';

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.loadError.set('Missing property id.');
      return;
    }
    this.api.getVerificationProperty(id).subscribe({
      next: (p) => {
        this.item.set(p);
        this.remarks = p.verificationRemarks ?? '';
        this.api
          .lookupRentBand({
            projectId: p.projectId,
            unitType: p.type,
            sizeSqFt: p.sizeSqFt,
            furnishing: p.furnishing,
            proposedRent: p.rent,
          })
          .subscribe({ next: (r) => this.rentBand.set(r) });
      },
      error: () => this.loadError.set('Property not found.'),
    });
  }

  canDecide(): boolean {
    const s = this.item()?.status;
    return s === 'Pending Verification' || s === 'Changes Required';
  }

  rentBandLine(): string {
    const r = this.rentBand();
    const p = this.item();
    if (!r || !p) {
      return '';
    }
    if (!r.bandsConfiguredForProject) {
      return 'No rent bands configured for this project.';
    }
    if (!r.matchFound) {
      return 'No matching rent band for this unit profile.';
    }
    const within = r.rentWithinBand ? 'within band' : 'outside band';
    return `Rent band: ₹${r.minRent?.toLocaleString()} – ₹${r.maxRent?.toLocaleString()} (${within}).`;
  }

  decide(decision: 'approve' | 'reject'): void {
    const id = this.item()?.id;
    if (!id) {
      return;
    }
    if (decision === 'reject' && !this.remarks.trim()) {
      this.actionError.set('Enter remarks for the owner.');
      return;
    }
    this.acting.set(true);
    this.actionError.set(null);
    this.api.verifyProperty(id, decision, this.remarks.trim() || undefined).subscribe({
      next: () => {
        this.acting.set(false);
        this.message.set(decision === 'approve' ? 'Published as Available.' : 'Sent back for changes.');
        void this.router.navigate(['/admin/verification']);
      },
      error: (e) => {
        this.acting.set(false);
        this.actionError.set(e?.error?.message ?? 'Action failed.');
      },
    });
  }
}