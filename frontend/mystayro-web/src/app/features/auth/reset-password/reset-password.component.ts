import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './reset-password.component.html',
})
export class ResetPasswordComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  password = '';
  confirm = '';

  async submit(): Promise<void> {
    if (this.password !== this.confirm) {
      return;
    }
    const ok = await this.auth.resetPassword(this.password);
    if (ok) {
      void this.router.navigate(['/login']);
    }
  }
}