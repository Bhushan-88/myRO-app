import { Component, inject, OnInit, signal } from '@angular/core';
import { MystayroApiService, ApiOwnerConsentDto } from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-consent',
  standalone: true,
  imports: [PageHeaderComponent],
  template: `
    <app-page-header title="Managed leasing consent" subtitle="OWN-002 / MYR-005 — versioned text stored on record." />

    @if (text()) {
      <p class="meta">Version {{ text()!.version }} · effective {{ text()!.effectiveDate }}</p>
      <div class="panel">
        <p class="purpose"><strong>Purpose:</strong> {{ text()!.purpose }}</p>
        <p>{{ text()!.text }}</p>
      </div>
    }

    @if (consent()) {
      <div class="panel status">
        <p><strong>Status:</strong> {{ consent()!.status }}</p>
        @if (consent()!.consentedAtUtc) {
          <p><strong>Recorded:</strong> {{ consent()!.consentedAtUtc!.slice(0, 10) }}</p>
        }
        @if (consent()!.adminRemarks) {
          <p><strong>Admin remarks:</strong> {{ consent()!.adminRemarks }}</p>
        }

        @if (consent()!.status === 'Pending') {
          <button type="button" class="btn-primary" style="width: auto" (click)="accept()">I accept — record consent</button>
        }
        @if (consent()!.status === 'Active') {
          <button type="button" class="btn-secondary" (click)="withdraw()">Request withdrawal</button>
        }
        @if (consent()!.status === 'WithdrawalRequested') {
          <p class="alert alert--info">Withdrawal pending admin review (MYR-124).</p>
        }
        @if (consent()!.status === 'Withdrawn') {
          <p class="alert alert--info">Managed leasing consent withdrawn per approved rules.</p>
        }
      </div>
    }

    @if (error()) {
      <p class="alert alert--error">{{ error() }}</p>
    }
  `,
  styles: [
    `
      .panel {
        background: var(--color-surface);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-5);
        max-width: 720px;
        margin-bottom: var(--space-4);
      }
      .meta {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
    `,
  ],
})
export class ConsentComponent implements OnInit {
  private readonly api = inject(MystayroApiService);

  readonly text = signal<{ version: string; effectiveDate: string; purpose: string; text: string } | null>(null);
  readonly consent = signal<ApiOwnerConsentDto | null>(null);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.api.getConsentText().subscribe({
      next: (t) => this.text.set(t),
    });
    this.api.getMyConsent().subscribe({
      next: (c) => this.consent.set(c),
      error: () => this.error.set('Owner sign-in required.'),
    });
  }

  accept(): void {
    const version = this.text()?.version ?? '1.2';
    this.api.recordConsent(version).subscribe({
      next: (c) => this.consent.set(c),
      error: (e) => this.error.set(e?.error?.message ?? 'Could not record consent.'),
    });
  }

  withdraw(): void {
    this.api.requestConsentWithdrawal().subscribe({
      next: (c) => this.consent.set(c),
      error: (e) => this.error.set(e?.error?.message ?? 'Withdrawal failed.'),
    });
  }
}