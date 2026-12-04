import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-placeholder',
  standalone: true,
  imports: [PageHeaderComponent],
  template: `
    <app-page-header [title]="title" [subtitle]="subtitle" />
    <div class="panel">
      <p>Screen scaffolded for navigation and UX review. Implement fields and actions per <code>docs/spec.md</code> §7.</p>
      <p>Requirement trace: {{ requirements }}</p>
    </div>
  `,
  styles: [
    `
      .panel {
        background: var(--color-surface);
        border: 1px dashed var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-5);
      }
    `,
  ],
})
export class PlaceholderComponent {
  private readonly route = inject(ActivatedRoute);

  readonly title = this.route.snapshot.data['title'] ?? 'Screen';
  readonly subtitle = this.route.snapshot.data['subtitle'] ?? '';
  readonly requirements = this.route.snapshot.data['requirements'] ?? '—';
}