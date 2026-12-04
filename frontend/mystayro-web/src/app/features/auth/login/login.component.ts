import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.component.html',
})
export class LoginComponent {
  private readonly auth = inject(AuthService);

  email = '';
  password = '';
  error = signal<string | null>(null);
  loading = signal(false);

  async submit(): Promise<void> {
    this.loading.set(true);
    this.error.set(null);
    const result = await this.auth.login(this.email, this.password);
    this.loading.set(false);
    if (result.ok) {
      this.auth.navigateToDashboard();
      return;
    }
    this.error.set(result.message ?? 'Login failed.');
  }
}