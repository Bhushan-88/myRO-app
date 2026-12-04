import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MystayroApiService, ApiProjectDto, ApiPropertyDetailDto } from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-owner-listing-form',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, RouterLink],
  template: `
    <app-page-header
      [title]="isEdit() ? 'Edit listing' : 'Create listing'"
      subtitle="MYR-142 / PROP-004 — submit for verification when consent is Active (MYR-006)."
    />

    @if (!hasConsent()) {
      <p class="alert alert--error">
        Active consent required before create/submit.
        <a routerLink="/owner/consent">Record consent</a>
      </p>
    }

    @if (loadError()) {
      <p class="alert alert--error">{{ loadError() }}</p>
    }

    <form class="form" (ngSubmit)="save()">
      <div class="form-field">
        <label for="project">Project</label>
        <select id="project" name="project" [(ngModel)]="projectId" (ngModelChange)="onProjectChange(); refreshRentBandHint()" required>
          <option value="">Select project</option>
          @for (p of projects(); track p.id) {
            <option [value]="p.id">{{ p.name }} ({{ p.city }})</option>
          }
        </select>
      </div>
      <div class="form-field">
        <label for="building">Building / wing</label>
        <select id="building" name="building" [(ngModel)]="buildingId" required [disabled]="!projectId">
          <option value="">Select building</option>
          @for (b of buildings(); track b.id) {
            <option [value]="b.id">{{ b.name }}</option>
          }
        </select>
      </div>
      <div class="form-field">
        <label for="unit">Unit code</label>
        <input id="unit" name="unit" [(ngModel)]="unitCode" required />
      </div>
      <div class="form-field">
        <label for="type">Unit type</label>
        <input
          id="type"
          name="type"
          [(ngModel)]="unitType"
          (ngModelChange)="refreshRentBandHint()"
          placeholder="e.g. 2 BHK"
          required
        />
      </div>
      <div class="form-field">
        <label for="size">Size (sq.ft)</label>
        <input id="size" name="size" type="number" [(ngModel)]="sizeSqFt" (ngModelChange)="refreshRentBandHint()" required />
      </div>
      <div class="form-field">
        <label for="furnishing">Furnishing</label>
        <select id="furnishing" name="furnishing" [(ngModel)]="furnishing" (ngModelChange)="refreshRentBandHint()">
          <option>Unfurnished</option>
          <option>Semi-furnished</option>
          <option>Fully furnished</option>
        </select>
      </div>
      <div class="form-field">
        <label for="rent">Proposed rent (₹/month)</label>
        <input
          id="rent"
          name="rent"
          type="number"
          [(ngModel)]="proposedRent"
          (ngModelChange)="refreshRentBandHint()"
          required
        />
        @if (rentBandHint()) {
          <p class="hint">{{ rentBandHint() }}</p>
        }
      </div>

      @if (status()) {
        <p><strong>Status:</strong> {{ status() }}</p>
      }

      <div class="actions">
        <button type="submit" class="btn-primary" style="width: auto" [disabled]="saving() || !hasConsent()">
          {{ saving() ? 'Saving…' : 'Save draft' }}
        </button>
        @if (propertyId()) {
          <button
            type="button"
            class="btn-secondary"
            [disabled]="saving() || !hasConsent()"
            (click)="submit()"
          >
            Submit for verification
          </button>
        }
      </div>
    </form>

    @if (message()) {
      <p class="alert alert--info">{{ message() }}</p>
    }
  `,
  styles: [
    `
      .form {
        max-width: 480px;
      }
      .actions {
        display: flex;
        flex-wrap: wrap;
        gap: var(--space-2);
        margin-top: var(--space-4);
      }
      .hint {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
        margin-top: var(--space-1);
      }
    `,
  ],
})
export class OwnerListingFormComponent implements OnInit {
  private readonly api = inject(MystayroApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly isEdit = signal(false);
  readonly propertyId = signal<string | null>(null);
  readonly hasConsent = signal(false);
  readonly projects = signal<ApiProjectDto[]>([]);
  readonly buildings = signal<{ id: string; name: string; wing?: string | null }[]>([]);
  readonly status = signal<string | null>(null);
  readonly saving = signal(false);
  readonly message = signal<string | null>(null);
  readonly loadError = signal<string | null>(null);
  readonly rentBandHint = signal<string | null>(null);

  projectId = '';
  buildingId = '';
  unitCode = '';
  unitType = '';
  sizeSqFt = 900;
  furnishing = 'Semi-furnished';
  proposedRent = 25000;

  ngOnInit(): void {
    this.api.getOwnerConsentStatus().subscribe({
      next: (r) => this.hasConsent.set(r.hasActiveConsent),
    });
    this.api.getProjects().subscribe({
      next: (p) => this.projects.set(p),
    });

    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit.set(true);
      this.propertyId.set(id);
      this.api.getOwnerProperty(id).subscribe({
        next: (p) => this.patchForm(p),
        error: () => this.loadError.set('Could not load listing.'),
      });
    }
  }

  onProjectChange(): void {
    this.buildingId = '';
    if (!this.projectId) {
      this.buildings.set([]);
      return;
    }
    this.api.getProjectBuildings(this.projectId).subscribe({
      next: (b) => this.buildings.set(b),
    });
  }

  private patchForm(p: ApiPropertyDetailDto): void {
    this.projectId = p.projectId;
    this.buildingId = p.buildingId ?? '';
    this.unitCode = p.unit;
    this.unitType = p.type;
    this.sizeSqFt = p.sizeSqFt;
    this.furnishing = p.furnishing;
    this.proposedRent = p.rent;
    this.status.set(p.status);
    this.onProjectChange();
    this.refreshRentBandHint();
  }

  refreshRentBandHint(): void {
    if (!this.projectId || !this.unitType) {
      this.rentBandHint.set(null);
      return;
    }
    this.api
      .lookupRentBand({
        projectId: this.projectId,
        unitType: this.unitType,
        sizeSqFt: this.sizeSqFt,
        furnishing: this.furnishing,
        proposedRent: this.proposedRent,
      })
      .subscribe({
        next: (r) => {
          if (!r.bandsConfiguredForProject) {
            this.rentBandHint.set('No rent bands configured for this project yet.');
            return;
          }
          if (!r.matchFound) {
            this.rentBandHint.set('No matching rent band for this unit profile.');
            return;
          }
          const label = r.bandLabel ? `${r.bandLabel}: ` : '';
          const within = r.rentWithinBand ? 'within band' : 'outside band — adjust before save';
          this.rentBandHint.set(`${label}₹${r.minRent?.toLocaleString()} – ₹${r.maxRent?.toLocaleString()} (${within}).`);
        },
      });
  }

  private body() {
    return {
      projectId: this.projectId,
      buildingId: this.buildingId,
      unitCode: this.unitCode,
      unitType: this.unitType,
      sizeSqFt: this.sizeSqFt,
      furnishing: this.furnishing,
      proposedRent: this.proposedRent,
    };
  }

  save(): void {
    this.saving.set(true);
    this.message.set(null);
    const id = this.propertyId();
    const req = id ? this.api.updateOwnerProperty(id, this.body()) : this.api.createOwnerProperty(this.body());
    req.subscribe({
      next: (p) => {
        this.saving.set(false);
        this.propertyId.set(p.id);
        this.status.set(p.status);
        this.message.set('Draft saved.');
        if (!this.isEdit()) {
          void this.router.navigate(['/owner/listing/edit', p.id]);
          this.isEdit.set(true);
        }
      },
      error: (e) => {
        this.saving.set(false);
        this.loadError.set(e?.error?.message ?? 'Save failed.');
      },
    });
  }

  submit(): void {
    const id = this.propertyId();
    if (!id) {
      return;
    }
    this.saving.set(true);
    this.api.submitOwnerProperty(id).subscribe({
      next: (p) => {
        this.saving.set(false);
        this.status.set(p.status);
        this.message.set('Submitted for MyStayRo verification (PROP-008).');
      },
      error: (e) => {
        this.saving.set(false);
        this.loadError.set(e?.error?.message ?? 'Submit failed.');
      },
    });
  }
}