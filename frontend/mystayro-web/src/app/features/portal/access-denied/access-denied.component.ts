import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-access-denied',
  standalone: true,
  imports: [PageHeaderComponent, RouterLink],
  template: `
    <app-page-header title="Access denied" subtitle="You do not have permission to view this area." />
    <a routerLink="..">Return to your dashboard</a>
  `,
})
export class AccessDeniedComponent {}