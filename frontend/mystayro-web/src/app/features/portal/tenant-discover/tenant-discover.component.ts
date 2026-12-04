import { Component, inject, OnInit, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MockDataService } from '../../../core/services/mock-data.service';
import { MystayroApiService, ApiPropertyDto, PropertySearchFilters } from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-tenant-discover',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, StatusBadgeComponent, RouterLink, DecimalPipe],
  template: `
    <app-page-header title="Discover flats" [subtitle]="subtitle()" />

    <form class="filters" (ngSubmit)="search()">
      <div class="form-field">
        <label for="city">City</label>
        <select id="city" name="city" [(ngModel)]="filters.city">
          <option value="">Any</option>
          @for (c of cities(); track c) {
            <option [value]="c">{{ c }}</option>
          }
        </select>
      </div>
      <div class="form-field">
        <label for="furnishing">Furnishing</label>
        <select id="furnishing" name="furnishing" [(ngModel)]="filters.furnishing">
          <option value="">Any</option>
          <option>Unfurnished</option>
          <option>Semi-furnished</option>
          <option>Fully furnished</option>
        </select>
      </div>
      <div class="form-field">
        <label for="type">Unit type</label>
        <input id="type" name="type" [(ngModel)]="filters.unitType" placeholder="2 BHK" />
      </div>
      <div class="form-field">
        <label for="minRent">Min rent</label>
        <input id="minRent" name="minRent" type="number" [(ngModel)]="filters.minRent" />
      </div>
      <div class="form-field">
        <label for="maxRent">Max rent</label>
        <input id="maxRent" name="maxRent" type="number" [(ngModel)]="filters.maxRent" />
      </div>
      <button type="submit" class="btn-primary" style="width: auto">Apply filters</button>
      <button type="button" class="btn-secondary" (click)="reset()">Reset</button>
    </form>

    @if (properties().length === 0) {
      <p class="empty">No listings match your filters.</p>
    }
    <div class="grid">
      @for (p of properties(); track p.id) {
        <article class="card">
          <h2>{{ p.projectName }}</h2>
          <p>{{ p.building }} · {{ p.unit }} · {{ p.type }}</p>
          <p>{{ p.furnishing }} · {{ p.sizeSqFt }} sq.ft</p>
          <p class="rent">₹{{ p.rent | number }}/month</p>
          <app-status-badge [label]="p.status" tone="success" />
          <a class="btn-secondary" [routerLink]="['/tenant/property', p.id]">View details</a>
        </article>
      }
    </div>
  `,
  styles: [
    `
      .filters {
        display: flex;
        flex-wrap: wrap;
        gap: var(--space-3);
        align-items: flex-end;
        margin-bottom: var(--space-5);
        max-width: 900px;
      }
      .filters .form-field {
        min-width: 120px;
      }
      .grid {
        display: grid;
        grid-template-columns: repeat(auto-fill, minmax(260px, 1fr));
        gap: var(--space-4);
      }
      .card {
        background: var(--color-surface);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-4);
        display: flex;
        flex-direction: column;
        gap: var(--space-2);
      }
      .rent {
        font-weight: 700;
      }
      .btn-secondary {
        margin-top: var(--space-2);
        text-align: center;
        text-decoration: none;
        color: var(--color-text);
      }
      .empty {
        color: var(--color-text-muted);
      }
    `,
  ],
})
export class TenantDiscoverComponent implements OnInit {
  private readonly data = inject(MockDataService);
  private readonly api = inject(MystayroApiService);

  readonly properties = signal<ApiPropertyDto[]>([]);
  readonly cities = signal<string[]>([]);
  readonly subtitle = signal('MYR-321 — filter available inventory.');

  filters: PropertySearchFilters = { availableOnly: true };

  ngOnInit(): void {
    this.api.getProjects().subscribe({
      next: (projects) => {
        const cities = [...new Set(projects.map((p) => p.city))].sort();
        this.cities.set(cities);
      },
    });
    this.search();
  }

  search(): void {
    this.api.searchProperties(this.filters).subscribe({
      next: (list) => this.properties.set(list),
      error: () => {
        const mock = this.data.getAvailableProperties().map((p) => ({
          id: p.id,
          projectName: p.projectName,
          building: p.building,
          unit: p.unit,
          type: p.type,
          sizeSqFt: p.sizeSqFt,
          furnishing: p.furnishing,
          rent: p.rent,
          status: p.status,
        }));
        this.properties.set(mock);
        this.subtitle.set('Fallback mock listings.');
      },
    });
  }

  reset(): void {
    this.filters = { availableOnly: true };
    this.search();
  }
}