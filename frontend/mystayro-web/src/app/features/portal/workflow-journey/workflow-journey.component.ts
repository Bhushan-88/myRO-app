import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-workflow-journey',
  standalone: true,
  imports: [PageHeaderComponent],
  template: `
    <app-page-header [title]="title" [subtitle]="subtitle" />
    <p class="source">Aligned with application flowchart &amp; spec §5 operational workflows.</p>
    <ol class="steps">
      @for (step of steps; track step; let i = $index) {
        <li>
          <span class="step-num">{{ i + 1 }}</span>
          {{ step }}
        </li>
      }
    </ol>
    <p class="req">Requirements: {{ requirements }}</p>
    <p class="note">Backend workflow APIs (MYR-330+) pending Phase 3 — UI shell for Speckit review.</p>
  `,
  styles: [
    `
      .source {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      .steps {
        margin: var(--space-4) 0;
        padding: 0;
        list-style: none;
        display: flex;
        flex-direction: column;
        gap: var(--space-3);
      }
      .steps li {
        display: flex;
        gap: var(--space-3);
        align-items: flex-start;
        padding: var(--space-3);
        background: var(--color-surface);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
      }
      .step-num {
        font-weight: 700;
        color: var(--color-primary);
        min-width: 1.5rem;
      }
      .req {
        font-size: var(--font-size-sm);
      }
      .note {
        font-size: var(--font-size-sm);
        padding: var(--space-3);
        background: var(--color-warning-bg);
        border-radius: var(--radius-sm);
      }
    `,
  ],
})
export class WorkflowJourneyComponent {
  private readonly route = inject(ActivatedRoute);

  readonly title = this.route.snapshot.data['title'] ?? 'Workflow';
  readonly subtitle = this.route.snapshot.data['subtitle'] ?? '';
  readonly requirements = this.route.snapshot.data['requirements'] ?? '—';
  readonly steps: string[] = this.route.snapshot.data['steps'] ?? [];
}