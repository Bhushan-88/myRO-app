import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  ApiRentBandDto,
  ApiProjectDto,
  MystayroApiService,
} from '../../../core/services/mystayro-api.service';
import { DataTableComponent } from '../../../shared/components/data-table/data-table.component';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-admin-rent-bands',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, DataTableComponent],
  template: `
    <app-page-header
      title="Rent band configuration"
      subtitle="MYR-007 / PROP-007 — project-wise min/max rent; owner listings validated on save."
    />

    <section class="panel">
      <h2>{{ editingId() ? 'Edit band' : 'Add band' }}</h2>
      @if (formError()) {
        <p class="alert alert--error">{{ formError() }}</p>
      }
      <form class="form-grid" (ngSubmit)="saveBand()">
        <div class="form-field">
          <label for="project">Project</label>
          <select id="project" name="project" [(ngModel)]="form.projectId" required>
            <option value="">Select</option>
            @for (p of projects(); track p.id) {
              <option [value]="p.id">{{ p.name }}</option>
            }
          </select>
        </div>
        <div class="form-field">
          <label for="label">Label (optional)</label>
          <input id="label" name="label" [(ngModel)]="form.label" />
        </div>
        <div class="form-field">
          <label for="unitType">Unit type (blank = any)</label>
          <input id="unitType" name="unitType" [(ngModel)]="form.unitType" placeholder="2 BHK" />
        </div>
        <div class="form-field">
          <label for="furnishing">Furnishing (blank = any)</label>
          <select id="furnishing" name="furnishing" [(ngModel)]="form.furnishing">
            <option value="">Any</option>
            <option>Unfurnished</option>
            <option>Semi-furnished</option>
            <option>Fully furnished</option>
          </select>
        </div>
        <div class="form-field">
          <label for="minSize">Min size (sq.ft)</label>
          <input id="minSize" name="minSize" type="number" [(ngModel)]="form.minSizeSqFt" />
        </div>
        <div class="form-field">
          <label for="maxSize">Max size (sq.ft)</label>
          <input id="maxSize" name="maxSize" type="number" [(ngModel)]="form.maxSizeSqFt" />
        </div>
        <div class="form-field">
          <label for="minRent">Min rent (₹)</label>
          <input id="minRent" name="minRent" type="number" [(ngModel)]="form.minRent" required />
        </div>
        <div class="form-field">
          <label for="maxRent">Max rent (₹)</label>
          <input id="maxRent" name="maxRent" type="number" [(ngModel)]="form.maxRent" required />
        </div>
        <div class="actions">
          <button type="submit" class="btn-primary" style="width: auto" [disabled]="saving()">
            {{ saving() ? 'Saving…' : editingId() ? 'Update band' : 'Add band' }}
          </button>
          @if (editingId()) {
            <button type="button" class="btn-secondary" (click)="resetForm()">Cancel edit</button>
          }
        </div>
      </form>
    </section>

    <h2 class="section-title">Configured bands</h2>
    <app-data-table [columns]="columns" [rows]="rows()" trackKey="rawId" />
    <ul class="band-actions">
      @for (b of bands(); track b.id) {
        <li>
          <button type="button" class="linkish" (click)="startEdit(b)">Edit {{ b.label || b.unitType || 'band' }}</button>
          <button type="button" class="linkish danger" (click)="remove(b.id)">Delete</button>
        </li>
      }
    </ul>
  `,
  styles: [
    `
      .panel {
        background: var(--color-surface);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-5);
        margin-bottom: var(--space-5);
      }
      .form-grid {
        display: grid;
        gap: var(--space-3);
        max-width: 520px;
      }
      .actions {
        display: flex;
        gap: var(--space-2);
        margin-top: var(--space-2);
      }
      .band-actions {
        list-style: none;
        padding: 0;
        margin: var(--space-3) 0;
        font-size: var(--font-size-sm);
      }
      .linkish {
        background: none;
        border: none;
        color: var(--color-primary);
        cursor: pointer;
        text-decoration: underline;
        margin-right: var(--space-3);
      }
      .danger {
        color: var(--color-danger, #b42318);
      }
    `,
  ],
})
export class AdminRentBandsComponent implements OnInit {
  private readonly api = inject(MystayroApiService);

  readonly projects = signal<ApiProjectDto[]>([]);
  readonly bands = signal<ApiRentBandDto[]>([]);
  readonly rows = signal<Record<string, string | number>[]>([]);
  readonly saving = signal(false);
  readonly formError = signal<string | null>(null);
  readonly editingId = signal<string | null>(null);

  readonly columns = [
    { key: 'project', header: 'Project' },
    { key: 'criteria', header: 'Criteria' },
    { key: 'range', header: 'Rent range' },
  ];

  form = this.emptyForm();

  ngOnInit(): void {
    this.api.getProjects().subscribe({ next: (p) => this.projects.set(p) });
    this.loadBands();
  }

  loadBands(): void {
    this.api.getRentBands().subscribe({
      next: (list) => {
        this.bands.set(list);
        this.rows.set(
          list.map((b) => ({
            rawId: b.id,
            project: b.projectName,
            criteria: [
              b.label,
              b.unitType,
              b.furnishing,
              b.minSizeSqFt != null || b.maxSizeSqFt != null
                ? `${b.minSizeSqFt ?? '—'}–${b.maxSizeSqFt ?? '—'} sq.ft`
                : null,
            ]
              .filter(Boolean)
              .join(' · '),
            range: `₹${b.minRent.toLocaleString()} – ₹${b.maxRent.toLocaleString()}`,
          }))
        );
      },
    });
  }

  saveBand(): void {
    this.saving.set(true);
    this.formError.set(null);
    const body = {
      projectId: this.form.projectId,
      label: this.form.label || undefined,
      unitType: this.form.unitType || undefined,
      furnishing: this.form.furnishing || undefined,
      minSizeSqFt: this.form.minSizeSqFt ?? undefined,
      maxSizeSqFt: this.form.maxSizeSqFt ?? undefined,
      minRent: this.form.minRent,
      maxRent: this.form.maxRent,
    };
    const id = this.editingId();
    const req = id ? this.api.updateRentBand(id, body) : this.api.createRentBand(body);
    req.subscribe({
      next: () => {
        this.saving.set(false);
        this.resetForm();
        this.loadBands();
      },
      error: (e) => {
        this.saving.set(false);
        this.formError.set(e?.error?.message ?? 'Save failed.');
      },
    });
  }

  startEdit(b: ApiRentBandDto): void {
    this.editingId.set(b.id);
    this.form = {
      projectId: b.projectId,
      label: b.label ?? '',
      unitType: b.unitType ?? '',
      furnishing: b.furnishing ?? '',
      minSizeSqFt: b.minSizeSqFt ?? null,
      maxSizeSqFt: b.maxSizeSqFt ?? null,
      minRent: b.minRent,
      maxRent: b.maxRent,
    };
  }

  remove(id: string): void {
    if (!confirm('Delete this rent band?')) {
      return;
    }
    this.api.deleteRentBand(id).subscribe({ next: () => this.loadBands() });
  }

  resetForm(): void {
    this.editingId.set(null);
    this.form = this.emptyForm();
  }

  private emptyForm() {
    return {
      projectId: '',
      label: '',
      unitType: '',
      furnishing: '',
      minSizeSqFt: null as number | null,
      maxSizeSqFt: null as number | null,
      minRent: 20000,
      maxRent: 30000,
    };
  }
}