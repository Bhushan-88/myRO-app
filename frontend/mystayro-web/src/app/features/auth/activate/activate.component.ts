import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-activate',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './activate.component.html',
})
export class ActivateComponent {
  private readonly auth = inject(AuthService);

  password = '';
  confirm = '';
  error = signal<string | null>(null);
  loading = signal(false);

  async submit(): Promise<void> {
    if (this.password.length < 8) {
      this.error.set('Password must be at least 8 characters.');
      return;
    }
    if (this.password !== this.confirm) {
      this.error.set('Passwords do not match.');
      return;
    }
    this.loading.set(true);
    try {
      await this.auth.completeActivation(this.password);
      this.auth.navigateToDashboard();
    } catch {
      this.error.set('Activation failed.');
    } finally {
      this.loading.set(false);
    }
  }
}