import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-otp',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './otp.component.html',
})
export class OtpComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  code = '';
  error = signal<string | null>(null);

  readonly hint = 'Use demo OTP 123456 (API-backed verification).';

  async submit(): Promise<void> {
    const ok = await this.auth.verifyOtp(this.code);
    if (!ok) {
      this.error.set('Invalid or expired OTP.');
      return;
    }
    const flow = this.route.snapshot.queryParamMap.get('flow');
    if (flow === 'reset') {
      const okReset = await this.auth.verifyResetOtp(this.code);
      if (!okReset) {
        this.error.set('Invalid or expired OTP.');
        return;
      }
      void this.router.navigate(['/auth/reset-password']);
      return;
    }
    void this.router.navigate(['/auth/activate']);
  }
}