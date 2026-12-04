import { Component, computed, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { NAV_BY_ROLE } from '../../core/constants/nav.config';
import { ROLE_LABELS, UserRole } from '../../core/models/user-role';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-app-shell',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app-shell.component.html',
  styleUrl: './app-shell.component.scss',
})
export class AppShellComponent {
  private readonly auth = inject(AuthService);

  readonly user = this.auth.user;
  readonly roleLabel = computed(() => {
    const role = this.user()?.role;
    return role ? ROLE_LABELS[role] : '';
  });

  readonly role = computed(() => this.user()?.role as UserRole | undefined);

  readonly navItems = computed(() => {
    const role = this.role();
    return role ? NAV_BY_ROLE[role] : [];
  });

  readonly basePath = computed(() => `/${this.role() ?? ''}`);

  logout(): void {
    this.auth.logout();
  }
}