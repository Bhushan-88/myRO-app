import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ROLE_LABELS, SELF_REGISTER_ROLES, UserRole } from '../../../core/models/user-role';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './register.component.html',
})
export class RegisterComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  fullName = '';
  email = '';
  phone = '';
  role: UserRole = 'owner';
  error = signal<string | null>(null);
  loading = signal(false);

  /** D-001 Option A — only owner and tenant may self-register. */
  readonly registerableRoles = SELF_REGISTER_ROLES;
  readonly roleLabels = ROLE_LABELS;

  async submit(): Promise<void> {
    this.error.set(null);
    this.loading.set(true);
    const result = await this.auth.startRegistration({
      fullName: this.fullName,
      email: this.email,
      phone: this.phone,
      role: this.role,
    });
    this.loading.set(false);
    if (!result.ok) {
      this.error.set(result.message ?? 'Registration blocked.');
      return;
    }
    void this.router.navigate(['/auth/otp'], { queryParams: { flow: 'register' } });
  }
}