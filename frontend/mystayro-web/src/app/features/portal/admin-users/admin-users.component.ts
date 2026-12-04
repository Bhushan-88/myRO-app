import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MystayroApiService, ApiAdminUserDto } from '../../../core/services/mystayro-api.service';
import { INVITE_ONLY_ROLES, ROLE_LABELS, UserRole } from '../../../core/models/user-role';
import { DataTableComponent } from '../../../shared/components/data-table/data-table.component';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, DataTableComponent],
  template: `
    <app-page-header
      title="Users &amp; permissions"
      subtitle="MYR-123 — invite-only roles (D-001). One role per account (D-002)."
    />

    <section class="panel">
      <h2>Provision account</h2>
      <p class="hint">Use for Admin, VTP, and Society (invitation-only). Owner/Tenant may also be created here if needed.</p>
      @if (formError()) {
        <div class="alert alert--error">{{ formError() }}</div>
      }
      @if (formSuccess()) {
        <div class="alert alert--info">{{ formSuccess() }}</div>
      }
      <form class="form-grid" (ngSubmit)="createUser()">
        <div class="form-field">
          <label for="fullName">Full name</label>
          <input id="fullName" name="fullName" [(ngModel)]="fullName" required />
        </div>
        <div class="form-field">
          <label for="email">Email</label>
          <input id="email" name="email" type="email" [(ngModel)]="email" required />
        </div>
        <div class="form-field">
          <label for="phone">Phone</label>
          <input id="phone" name="phone" [(ngModel)]="phone" />
        </div>
        <div class="form-field">
          <label for="role">Role</label>
          <select id="role" name="role" [(ngModel)]="role">
            @for (r of provisionRoles; track r) {
              <option [value]="r">{{ roleLabels[r] }}</option>
            }
          </select>
        </div>
        <div class="form-field">
          <label for="password">Initial password</label>
          <input id="password" name="password" type="password" [(ngModel)]="password" required />
        </div>
        <button type="submit" class="btn-primary" style="width: auto" [disabled]="saving()">
          {{ saving() ? 'Creating…' : 'Create user' }}
        </button>
      </form>
      <p class="hint">Email invite delivery is simulated — share credentials securely until MYR-011 is approved.</p>
    </section>

    <h2 class="section-title">All users</h2>
    <app-data-table [columns]="columns" [rows]="rows()" trackKey="id" />
    @if (loadError()) {
      <p class="alert alert--error">{{ loadError() }}</p>
    }
  `,
  styles: [
    `
      .panel {
        background: var(--color-surface);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-5);
        margin-bottom: var(--space-5);
      }
      .form-grid {
        display: grid;
        gap: var(--space-3);
        max-width: 480px;
      }
      .hint {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      .section-title {
        font-size: var(--font-size-lg);
        margin-bottom: var(--space-3);
      }
    `,
  ],
})
export class AdminUsersComponent implements OnInit {
  private readonly api = inject(MystayroApiService);

  readonly columns = [
    { key: 'email', header: 'Email' },
    { key: 'name', header: 'Name' },
    { key: 'role', header: 'Role' },
    { key: 'active', header: 'Active' },
  ];

  readonly rows = signal<Record<string, string | number>[]>([]);
  readonly loadError = signal<string | null>(null);
  readonly formError = signal<string | null>(null);
  readonly formSuccess = signal<string | null>(null);
  readonly saving = signal(false);

  readonly provisionRoles: UserRole[] = [...INVITE_ONLY_ROLES, 'owner', 'tenant'];
  readonly roleLabels = ROLE_LABELS;

  fullName = '';
  email = '';
  phone = '';
  role: UserRole = 'vtp';
  password = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.api.getAdminUsers().subscribe({
      next: (users) => {
        this.rows.set(
          users.map((u) => ({
            id: u.id,
            email: u.email,
            name: u.fullName,
            role: u.role,
            active: u.isActive ? 'Yes' : 'No',
          }))
        );
      },
      error: () => this.loadError.set('Sign in as admin and ensure API is running.'),
    });
  }

  createUser(): void {
    this.formError.set(null);
    this.formSuccess.set(null);
    this.saving.set(true);
    this.api
      .createAdminUser({
        email: this.email,
        fullName: this.fullName,
        phone: this.phone || undefined,
        role: this.role,
        password: this.password,
      })
      .subscribe({
        next: () => {
          this.formSuccess.set(`User ${this.email} created.`);
          this.password = '';
          this.saving.set(false);
          this.load();
        },
        error: (err) => {
          this.saving.set(false);
          this.formError.set(err?.error?.message ?? 'Create failed.');
        },
      });
  }
}