import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-kpi-card',
  standalone: true,
  template: `
    <article class="kpi">
      <p class="kpi__label">{{ label }}</p>
      <p class="kpi__value">{{ value }}</p>
      @if (hint) {
        <p class="kpi__hint">{{ hint }}</p>
      }
    </article>
  `,
  styles: [
    `
      .kpi {
        background: var(--color-surface);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-4);
        box-shadow: var(--shadow-sm);
      }
      .kpi__label {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
        margin-bottom: var(--space-2);
      }
      .kpi__value {
        font-size: var(--font-size-2xl);
        font-weight: 700;
        color: var(--color-text);
        margin-bottom: var(--space-1);
      }
      .kpi__hint {
        font-size: var(--font-size-xs);
        margin: 0;
      }
    `,
  ],
})
export class KpiCardComponent {
  @Input({ required: true }) label = '';
  @Input({ required: true }) value = '';
  @Input() hint = '';
}