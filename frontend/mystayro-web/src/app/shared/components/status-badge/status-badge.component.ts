import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-status-badge',
  standalone: true,
  template: `<span class="badge" [attr.data-tone]="tone">{{ label }}</span>`,
  styles: [
    `
      .badge {
        display: inline-block;
        padding: 0.15rem 0.5rem;
        border-radius: var(--radius-sm);
        font-size: var(--font-size-xs);
        font-weight: 600;
        border: 1px solid var(--color-border);
        background: var(--color-surface);
        color: var(--color-text);
      }
      .badge[data-tone='success'] {
        background: var(--color-success-bg);
        color: var(--color-success);
        border-color: transparent;
      }
      .badge[data-tone='warning'] {
        background: var(--color-warning-bg);
        color: var(--color-warning);
        border-color: transparent;
      }
      .badge[data-tone='danger'] {
        background: var(--color-danger-bg);
        color: var(--color-danger);
        border-color: transparent;
      }
      .badge[data-tone='info'] {
        background: var(--color-info-bg);
        color: var(--color-info);
        border-color: transparent;
      }
    `,
  ],
})
export class StatusBadgeComponent {
  @Input({ required: true }) label = '';
  @Input() tone: 'default' | 'success' | 'warning' | 'danger' | 'info' = 'default';
}