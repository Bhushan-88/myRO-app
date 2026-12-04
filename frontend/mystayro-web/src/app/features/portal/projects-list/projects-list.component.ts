import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MystayroApiService, ApiProjectDto } from '../../../core/services/mystayro-api.service';
import { AuthService } from '../../../core/services/auth.service';
import { DataTableComponent } from '../../../shared/components/data-table/data-table.component';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-projects-list',
  standalone: true,
  imports: [PageHeaderComponent, DataTableComponent, RouterLink],
  template: `
    <app-page-header
      title="Projects"
      subtitle="PROP-001 / PROP-002 — portfolio and building hierarchy."
    />

    @if (isAdmin()) {
      <p class="toolbar">
        <a routerLink="/admin/projects/new" class="btn-primary" style="width: auto; display: inline-block; text-decoration: none">
          New project
        </a>
      </p>
    }

    @if (isAdmin()) {
      <ul class="project-links">
        @for (p of projects(); track p.id) {
          <li>
            <a [routerLink]="['/admin/projects', p.id]">{{ p.name }}</a>
            <span class="meta">{{ p.city }} · {{ p.buildingCount }} buildings · {{ p.propertyCount }} units</span>
          </li>
        }
      </ul>
    } @else {
      <app-data-table [columns]="columns" [rows]="rows()" />
    }

    @if (loadError()) {
      <p class="alert alert--error">{{ loadError() }}</p>
    }
  `,
  styles: [
    `
      .toolbar {
        margin-bottom: var(--space-4);
      }
      .project-links {
        list-style: none;
        margin: 0;
        padding: 0;
      }
      .project-links li {
        padding: var(--space-3);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        margin-bottom: var(--space-2);
        background: var(--color-surface);
      }
      .project-links a {
        font-weight: 600;
      }
      .meta {
        display: block;
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
        margin-top: var(--space-1);
      }
    `,
  ],
})
export class ProjectsListComponent implements OnInit {
  private readonly api = inject(MystayroApiService);
  private readonly auth = inject(AuthService);

  readonly columns = [
    { key: 'name', header: 'Project' },
    { key: 'city', header: 'City' },
    { key: 'buildings', header: 'Buildings' },
    { key: 'units', header: 'Units' },
    { key: 'society', header: 'Society' },
  ];

  readonly projects = signal<ApiProjectDto[]>([]);
  readonly rows = signal<Record<string, string | number>[]>([]);
  readonly loadError = signal<string | null>(null);

  isAdmin(): boolean {
    return this.auth.user()?.role === 'admin';
  }

  ngOnInit(): void {
    this.api.getProjects().subscribe({
      next: (list) => {
        this.projects.set(list);
        this.rows.set(
          list.map((p) => ({
            id: p.id,
            name: p.name,
            city: p.city,
            buildings: p.buildingCount,
            units: p.propertyCount,
            society: p.societyFormed ? 'Formed' : 'Not formed',
          }))
        );
      },
      error: () => this.loadError.set('Unable to load projects. Sign in and ensure the API is running.'),
    });
  }
}