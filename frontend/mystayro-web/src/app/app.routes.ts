import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { UserRole } from './core/models/user-role';
import { AuthLayoutComponent } from './layouts/auth-layout/auth-layout.component';
import { AppShellComponent } from './layouts/app-shell/app-shell.component';
import { MemberGatewayComponent } from './features/gateway/member-gateway.component';
import { PrototypeWalkthroughComponent } from './features/gateway/prototype-walkthrough.component';
import { LandingComponent } from './features/landing/landing.component';
import { LoginComponent } from './features/auth/login/login.component';
import { RegisterComponent } from './features/auth/register/register.component';
import { OtpComponent } from './features/auth/otp/otp.component';
import { ActivateComponent } from './features/auth/activate/activate.component';
import { ForgotPasswordComponent } from './features/auth/forgot-password/forgot-password.component';
import { ResetPasswordComponent } from './features/auth/reset-password/reset-password.component';
import { SessionExpiredComponent } from './features/auth/session-expired/session-expired.component';
import { portalRoutesForRole } from './features/portal/portal.routes';

function shellRoute(path: string, role: UserRole): Routes[number] {
  return {
    path,
    canActivate: [authGuard, roleGuard([role])],
    component: AppShellComponent,
    children: portalRoutesForRole(role),
  };
}

export const routes: Routes = [
  { path: '', component: MemberGatewayComponent },
  { path: 'welcome', component: LandingComponent },
  { path: 'prototype-walkthrough', component: PrototypeWalkthroughComponent },
  {
    path: 'login',
    component: LoginComponent,
    canActivate: [guestGuard],
  },
  { path: 'session-expired', component: SessionExpiredComponent },
  {
    path: 'auth',
    component: AuthLayoutComponent,
    canActivate: [guestGuard],
    children: [
      { path: '', redirectTo: 'register', pathMatch: 'full' },
      { path: 'register', component: RegisterComponent },
      { path: 'otp', component: OtpComponent },
      { path: 'activate', component: ActivateComponent },
      { path: 'forgot-password', component: ForgotPasswordComponent },
      { path: 'reset-password', component: ResetPasswordComponent },
    ],
  },
  shellRoute('admin', 'admin'),
  shellRoute('owner', 'owner'),
  shellRoute('tenant', 'tenant'),
  shellRoute('vtp', 'vtp'),
  shellRoute('society', 'society'),
  { path: '**', redirectTo: '' },
];