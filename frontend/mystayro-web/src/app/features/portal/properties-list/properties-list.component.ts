import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { MockDataService } from '../../../core/services/mock-data.service';
import { MystayroApiService } from '../../../core/services/mystayro-api.service';
import { DataTableComponent } from '../../../shared/components/data-table/data-table.component';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-properties-list',
  standalone: true,
  imports: [PageHeaderComponent, DataTableComponent, RouterLink],
  template: `
    <app-page-header [title]="title()" [subtitle]="subtitle()">
      @if (isOwner()) {
        <a routerLink="/owner/listing/new" class="btn-secondary">Create listing</a>
      }
    </app-page-header>
    <app-data-table [columns]="columns" [rows]="rows()" />
    <p class="note">{{ summary() }}</p>
    @if (isOwner()) {
      <p class="note"><a routerLink="/owner/consent">Consent</a> must be Active to submit listings.</p>
    }
  `,
  styles: [
    `
      .note {
        margin-top: var(--space-4);
        font-size: var(--font-size-sm);
      }
    `,
  ],
})
export class PropertiesListComponent implements OnInit {
  private readonly data = inject(MockDataService);
  private readonly api = inject(MystayroApiService);
  private readonly auth = inject(AuthService);

  readonly isOwner = () => this.auth.user()?.role === 'owner';
  readonly title = () => (this.isOwner() ? 'My properties' : 'Property inventory');

  readonly columns = [
    { key: 'id', header: 'ID' },
    { key: 'project', header: 'Project' },
    { key: 'unit', header: 'Unit' },
    { key: 'type', header: 'Type' },
    { key: 'rent', header: 'Rent (₹)' },
    { key: 'status', header: 'Status' },
  ];

  readonly rows = signal<Record<string, string | number>[]>([]);
  readonly subtitle = signal('Loading…');
  readonly summary = signal('');

  ngOnInit(): void {
    const load$ = this.isOwner() ? this.api.getOwnerProperties() : this.api.getProperties();
    load$.subscribe({
      next: (list) => {
        this.rows.set(
          list.map((p) => ({
            id: p.id.slice(0, 8),
            project: p.projectName,
            unit: `${p.building} · ${p.unit}`,
            type: p.type,
            rent: p.rent,
            status: p.status,
          }))
        );
        const pending = list.filter((p) => p.status === 'Pending Verification').length;
        const available = list.filter((p) => p.status === 'Available').length;
        this.summary.set(`Admin verification queue: ${pending} pending · ${available} available for tenants`);
        this.subtitle.set('PROP-009 — data from API.');
      },
      error: () => this.loadMock(),
    });
  }

  private loadMock(): void {
    this.rows.set(
      this.data.properties.map((p) => ({
        id: p.id,
        project: p.projectName,
        unit: `${p.building} · ${p.unit}`,
        type: p.type,
        rent: p.rent,
        status: p.status,
      }))
    );
    this.subtitle.set('Fallback mock data — API offline.');
    const pending = this.data.properties.filter((p) => p.status === 'Pending Verification').length;
    const available = this.data.properties.filter((p) => p.status === 'Available').length;
    this.summary.set(`Admin verification queue: ${pending} pending · ${available} available for tenants`);
  }
}