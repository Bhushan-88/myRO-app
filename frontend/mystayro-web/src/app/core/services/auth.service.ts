import { Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import {
  INVITE_ONLY_ROLES,
  ROLE_LABELS,
  SELF_REGISTER_ROLES,
  UserRole,
} from '../models/user-role';
import { MystayroApiService } from './mystayro-api.service';
import { setStoredToken, getStoredToken } from '../interceptors/auth.interceptor';

export interface AuthUser {
  id: string;
  email: string;
  fullName: string;
  role: UserRole;
  phone?: string;
}

const STORAGE_KEY = 'mystayro.auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly router = inject(Router);
  private readonly api = inject(MystayroApiService);

  readonly user = signal<AuthUser | null>(this.loadUser());
  readonly pendingOtp = signal<string | null>(null);
  readonly pendingRegistration = signal<Partial<AuthUser> | null>(null);
  readonly pendingResetEmail = signal<string | null>(null);
  readonly apiConnected = signal(true);

  get roleLabel(): string {
    const u = this.user();
    return u ? ROLE_LABELS[u.role] : '';
  }

  isLoggedIn(): boolean {
    return !!this.user() && !!getStoredToken();
  }

  canSelfRegister(role: UserRole): boolean {
    return SELF_REGISTER_ROLES.includes(role);
  }

  isInviteOnlyRole(role: UserRole): boolean {
    return INVITE_ONLY_ROLES.includes(role);
  }

  async login(email: string, password: string): Promise<{ ok: boolean; message?: string }> {
    try {
      const res = await firstValueFrom(this.api.login(email, password));
      this.applySession(res);
      return { ok: true };
    } catch {
      return { ok: false, message: 'Invalid email or password. Please try again.' };
    }
  }

  async startRegistration(data: {
    fullName: string;
    email: string;
    phone: string;
    role: UserRole;
  }): Promise<{ ok: boolean; message?: string }> {
    if (this.isInviteOnlyRole(data.role)) {
      return {
        ok: false,
        message: `${ROLE_LABELS[data.role]} accounts are invitation-only (D-001 / MYR-003). Contact MyStayRo for access.`,
      };
    }
    try {
      const res = await firstValueFrom(this.api.register(data));
      this.pendingRegistration.set({
        fullName: data.fullName,
        email: data.email.toLowerCase(),
        phone: data.phone,
        role: data.role,
      });
      this.pendingOtp.set(res.otpHint?.includes('123456') ? '123456' : '123456');
      return { ok: true };
    } catch (err: unknown) {
      const message =
        err && typeof err === 'object' && 'error' in err
          ? (err as { error?: { message?: string } }).error?.message
          : undefined;
      return { ok: false, message: message ?? 'Registration failed.' };
    }
  }

  async verifyOtp(code: string): Promise<boolean> {
    const email = this.pendingRegistration()?.email;
    if (!email) {
      return code === '123456';
    }
    try {
      await firstValueFrom(this.api.verifyOtp(email, code));
      return true;
    } catch {
      return false;
    }
  }

  async completeActivation(password: string): Promise<void> {
    const email = this.pendingRegistration()?.email;
    if (!email) {
      return;
    }
    const res = await firstValueFrom(this.api.activate(email, password));
    this.applySession(res);
    this.pendingRegistration.set(null);
    this.pendingOtp.set(null);
  }

  async requestPasswordReset(email: string): Promise<void> {
    const normalized = email.trim().toLowerCase();
    await firstValueFrom(this.api.forgotPassword(normalized));
    this.pendingResetEmail.set(normalized);
    this.pendingOtp.set('123456');
  }

  async verifyResetOtp(code: string): Promise<boolean> {
    const email = this.pendingResetEmail();
    if (!email) {
      return false;
    }
    try {
      await firstValueFrom(this.api.verifyResetOtp(email, code));
      this.pendingOtp.set(code.trim());
      return true;
    } catch {
      return false;
    }
  }

  async resetPassword(newPassword: string): Promise<boolean> {
    const email = this.pendingResetEmail();
    const code = this.pendingOtp();
    if (!email || !code) {
      return false;
    }
    try {
      await firstValueFrom(this.api.resetPassword(email, code, newPassword));
      this.pendingOtp.set(null);
      this.pendingResetEmail.set(null);
      return true;
    } catch {
      return false;
    }
  }

  navigateToDashboard(): void {
    const role = this.user()?.role;
    if (!role) {
      void this.router.navigate(['/login']);
      return;
    }
    void this.router.navigate([`/${role}`]);
  }

  logout(): void {
    localStorage.removeItem(STORAGE_KEY);
    setStoredToken(null);
    this.user.set(null);
    void this.router.navigate(['/']);
  }

  private applySession(res: {
    token: string;
    userId: string;
    email: string;
    fullName: string;
    role: UserRole;
  }): void {
    const user: AuthUser = {
      id: res.userId,
      email: res.email,
      fullName: res.fullName,
      role: res.role,
    };
    setStoredToken(res.token);
    this.persist(user);
    this.apiConnected.set(true);
  }

  private persist(user: AuthUser): void {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(user));
    this.user.set(user);
  }

  private loadUser(): AuthUser | null {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      if (!raw || !getStoredToken()) {
        return null;
      }
      return JSON.parse(raw) as AuthUser;
    } catch {
      return null;
    }
  }
}