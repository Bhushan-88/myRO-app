import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { AuthService } from '../../../core/services/auth.service';
import { MystayroApiService } from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [PageHeaderComponent, DatePipe],
  template: `
    <app-page-header title="Profile &amp; account" subtitle="Live account from API (AUTH-008)." />
    @if (error()) {
      <p class="alert alert--error">{{ error() }}</p>
    }
    @if (profile(); as p) {
      <dl class="profile">
        <dt>Name</dt>
        <dd>{{ p.fullName }}</dd>
        <dt>Email</dt>
        <dd>{{ p.email }}</dd>
        <dt>Role</dt>
        <dd>{{ p.role }}</dd>
        @if (p.phone) {
          <dt>Phone</dt>
          <dd>{{ p.phone }}</dd>
        }
        <dt>Member since</dt>
        <dd>{{ p.createdAtUtc | date: 'mediumDate' }}</dd>
      </dl>
    }
  `,
  styles: [
    `
      .profile {
        display: grid;
        grid-template-columns: 120px 1fr;
        gap: var(--space-2) var(--space-4);
        max-width: 400px;
      }
      dt {
        font-weight: 600;
        color: var(--color-text-muted);
      }
    `,
  ],
})
export class ProfileComponent implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly api = inject(MystayroApiService);

  readonly profile = signal<{
    fullName: string;
    email: string;
    role: string;
    phone?: string | null;
    createdAtUtc: string;
  } | null>(null);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.api.getProfile().subscribe({
      next: (p) => this.profile.set(p),
      error: () => {
        const u = this.auth.user();
        if (u) {
          this.profile.set({
            fullName: u.fullName,
            email: u.email,
            role: u.role,
            createdAtUtc: new Date().toISOString(),
          });
        }
        this.error.set('Could not load profile from API.');
      },
    });
  }
}