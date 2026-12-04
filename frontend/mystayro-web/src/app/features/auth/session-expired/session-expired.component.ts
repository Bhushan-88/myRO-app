import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-session-expired',
  standalone: true,
  imports: [PageHeaderComponent, RouterLink],
  template: `
    <div class="auth-card">
      <app-page-header title="Session expired" subtitle="MYR-105 — please sign in again (spec shared screens)." />
      <a routerLink="/login" class="btn-primary" style="display: inline-block; text-align: center">Return to login</a>
    </div>
  `,
})
export class SessionExpiredComponent {}