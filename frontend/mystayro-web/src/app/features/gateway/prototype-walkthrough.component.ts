import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-prototype-walkthrough',
  standalone: true,
  imports: [RouterLink],
  template: `
    <article class="walkthrough">
      <header>
        <p class="eyebrow">MYR-176 — Phase 1 exit</p>
        <h1>Five-role prototype walkthrough</h1>
        <p>
          Demo password for all accounts: <code>{{ demoPassword }}</code>. API:
          <code>http://localhost:5091</code> —
          <a href="http://localhost:5091/scalar/v1" target="_blank" rel="noopener">OpenAPI (Scalar)</a>.
        </p>
        <a routerLink="/login" class="btn btn--primary">Sign in to start</a>
        <a routerLink="/" class="btn btn--ghost">← Registration portal</a>
      </header>

      <section>
        <h2>Demo accounts</h2>
        <table>
          <thead>
            <tr>
              <th>Role</th>
              <th>Email</th>
              <th>Start route</th>
            </tr>
          </thead>
          <tbody>
            @for (row of demoAccounts; track row.email) {
              <tr>
                <td>{{ row.role }}</td>
                <td>{{ row.email }}</td>
                <td>{{ row.route }}</td>
              </tr>
            }
          </tbody>
        </table>
      </section>

      <section>
        <h2>Must-see per role</h2>
        <ul>
          <li><strong>Admin</strong> — reports, revenue, enquiry close → tenancy, document download, audit</li>
          <li><strong>VTP</strong> — inventory, leasing, service summary, revenue (VTP share)</li>
          <li><strong>Owner</strong> — listings, consent, file upload on /owner/uploads</li>
          <li><strong>Tenant</strong> — discover, documents upload, leasing-progress milestones</li>
          <li><strong>Society</strong> — tenancies, revenue share, reports &amp; resident services</li>
        </ul>
      </section>

      <section>
        <h2>Exit gate (MYR-178)</h2>
        <ul class="checklist">
          <li>All five dashboards load with live KPIs</li>
          <li>No placeholder pages in role navigation</li>
          <li>Traceability: <code>docs/traceability/screen-requirement-map.md</code></li>
          <li>Feedback: <code>docs/workflows/ui-feedback-log.md</code></li>
          <li>UAT API script: <code>docs/workflows/five-role-uat-api.ps1</code> (MYR-514)</li>
          <li>UAT sign-off: <code>docs/workflows/uat-signoff-sheet.md</code></li>
          <li>Pilot readiness: <code>docs/workflows/pilot-readiness-validation.ps1</code> (MYR-605)</li>
        </ul>
      </section>
    </article>
  `,
  styles: [
    `
      .walkthrough {
        max-width: 720px;
        margin: 0 auto;
        padding: var(--space-6);
      }
      .eyebrow {
        text-transform: uppercase;
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      table {
        width: 100%;
        border-collapse: collapse;
        font-size: var(--font-size-sm);
        margin: var(--space-3) 0;
      }
      th,
      td {
        border: 1px solid var(--color-border);
        padding: var(--space-2);
        text-align: left;
      }
      .btn {
        display: inline-block;
        margin-right: var(--space-3);
        margin-top: var(--space-3);
      }
      .checklist {
        line-height: 1.6;
      }
      code {
        font-size: 0.9em;
      }
    `,
  ],
})
export class PrototypeWalkthroughComponent {
  readonly demoPassword = 'Demo@123';

  readonly demoAccounts = [
    { role: 'Admin', email: 'admin@mystayro.com', route: '/admin' },
    { role: 'VTP', email: 'vtp@demo.com', route: '/vtp' },
    { role: 'Owner', email: 'owner@demo.com', route: '/owner' },
    { role: 'Tenant', email: 'tenant@demo.com', route: '/tenant/discover' },
    { role: 'Society', email: 'society@demo.com', route: '/society' },
  ];
}