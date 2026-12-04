import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import {
  ApiBuildingDto,
  ApiProjectDetailDto,
  MystayroApiService,
} from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-admin-project-detail',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, RouterLink],
  template: `
    <app-page-header
      [title]="isNew() ? 'New project' : 'Project detail'"
      subtitle="MYR-404 / MYR-310–311 — PROP-001 project profile; PROP-002 buildings and wings."
    />

    @if (loadError()) {
      <p class="alert alert--error">{{ loadError() }}</p>
    }

    <section class="panel">
      <h2>Project</h2>
      @if (formError()) {
        <p class="alert alert--error">{{ formError() }}</p>
      }
      @if (message()) {
        <p class="alert alert--info">{{ message() }}</p>
      }
      <form class="form-grid" (ngSubmit)="saveProject()">
        <div class="form-field">
          <label for="name">Name</label>
          <input id="name" name="name" [(ngModel)]="name" required />
        </div>
        <div class="form-field">
          <label for="city">City</label>
          <input id="city" name="city" [(ngModel)]="city" required />
        </div>
        <hr class="form-sep" aria-hidden="true" />
        <div class="form-field checkbox-field">
          <label>
            <input type="checkbox" [(ngModel)]="societyFormed" name="societyFormed" />
            Society formed
          </label>
        </div>
        @if (societyFormed) {
          <div class="form-field">
            <label for="societyDate">Society effective date</label>
            <input id="societyDate" name="societyDate" type="date" [(ngModel)]="societyDate" required />
          </div>
        }
        <div class="actions">
          <button type="submit" class="btn-primary" style="width: auto" [disabled]="saving()">
            {{ saving() ? 'Saving…' : isNew() ? 'Create project' : 'Save project' }}
          </button>
          @if (!isNew()) {
            <button type="button" class="btn-secondary" (click)="deleteProject()" [disabled]="saving()">
              Delete project
            </button>
          }
        </div>
      </form>
    </section>

    @if (!isNew()) {
      <section class="panel">
        <h2>Buildings / wings</h2>
        @if (buildingError()) {
          <p class="alert alert--error">{{ buildingError() }}</p>
        }
        <form class="form-grid" (ngSubmit)="saveBuilding()">
          <div class="form-field">
            <label for="bName">Building name</label>
            <input id="bName" name="bName" [(ngModel)]="buildingName" required />
          </div>
          <div class="form-field">
            <label for="wing">Wing (optional)</label>
            <input id="wing" name="wing" [(ngModel)]="buildingWing" />
          </div>
          <div class="actions">
            <button type="submit" class="btn-primary" style="width: auto" [disabled]="savingBuilding()">
              {{ savingBuilding() ? 'Saving…' : editingBuildingId() ? 'Update building' : 'Add building' }}
            </button>
            @if (editingBuildingId()) {
              <button type="button" class="btn-secondary" (click)="resetBuildingForm()">Cancel</button>
            }
          </div>
        </form>

        <ul class="buildings">
          @for (b of buildings(); track b.id) {
            <li>
              <strong>{{ b.name }}</strong>
              @if (b.wing) {
                <span class="muted"> · Wing {{ b.wing }}</span>
              }
              <button type="button" class="linkish" (click)="editBuilding(b)">Edit</button>
              <button type="button" class="linkish danger" (click)="removeBuilding(b.id)">Delete</button>
            </li>
          }
        </ul>
      </section>
    }

    <p><a routerLink="/admin/projects">← All projects</a></p>
  `,
  styles: [
    `
      .panel {
        background: var(--color-surface);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-5);
        margin-bottom: var(--space-5);
        max-width: 560px;
      }
      .form-grid {
        display: grid;
        gap: var(--space-3);
      }
      .form-sep {
        width: 100%;
        border: none;
        border-top: 1px solid var(--color-border);
        margin: var(--space-2) 0;
      }
      .checkbox-field label {
        display: flex;
        align-items: center;
        gap: var(--space-2);
      }
      .actions {
        display: flex;
        flex-wrap: wrap;
        gap: var(--space-2);
      }
      .buildings {
        list-style: none;
        padding: 0;
        margin: var(--space-4) 0 0;
        font-size: var(--font-size-sm);
      }
      .buildings li {
        padding: var(--space-2) 0;
        border-bottom: 1px solid var(--color-border);
      }
      .linkish {
        background: none;
        border: none;
        color: var(--color-primary);
        cursor: pointer;
        text-decoration: underline;
        margin-left: var(--space-3);
        font-size: inherit;
      }
      .danger {
        color: var(--color-danger, #b42318);
      }
      .muted {
        color: var(--color-text-muted);
      }
    `,
  ],
})
export class AdminProjectDetailComponent implements OnInit {
  private readonly api = inject(MystayroApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly projectId = signal<string | null>(null);
  readonly isNew = computed(() => !this.projectId());
  readonly buildings = signal<ApiBuildingDto[]>([]);
  readonly saving = signal(false);
  readonly savingBuilding = signal(false);
  readonly loadError = signal<string | null>(null);
  readonly formError = signal<string | null>(null);
  readonly buildingError = signal<string | null>(null);
  readonly message = signal<string | null>(null);
  readonly editingBuildingId = signal<string | null>(null);

  name = '';
  city = '';
  societyFormed = false;
  societyDate = '';

  buildingName = '';
  buildingWing = '';

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      return;
    }
    this.projectId.set(id);
    this.loadProject(id);
  }

  private loadProject(id: string): void {
    this.api.getProject(id).subscribe({
      next: (p) => this.patchProject(p),
      error: () => this.loadError.set('Project not found.'),
    });
  }

  private patchProject(p: ApiProjectDetailDto): void {
    this.name = p.name;
    this.city = p.city;
    this.societyFormed = p.societyFormed;
    this.societyDate = p.societyFormedEffectiveDate?.slice(0, 10) ?? '';
    this.buildings.set(p.buildings);
  }

  private projectBody() {
    return {
      name: this.name,
      city: this.city,
      societyFormed: this.societyFormed,
      societyFormedEffectiveDate: this.societyFormed ? `${this.societyDate}T00:00:00Z` : null,
    };
  }

  saveProject(): void {
    if (this.societyFormed && !this.societyDate) {
      this.formError.set('Society effective date is required.');
      return;
    }
    this.saving.set(true);
    this.formError.set(null);
    this.message.set(null);
    const id = this.projectId();
    const req = id
      ? this.api.updateProject(id, this.projectBody())
      : this.api.createProject(this.projectBody());
    req.subscribe({
      next: (p) => {
        this.saving.set(false);
        this.message.set(id ? 'Project saved.' : 'Project created.');
        if (!id) {
          void this.router.navigate(['/admin/projects', p.id]);
          this.projectId.set(p.id);
        }
        this.patchProject(p);
      },
      error: (e) => {
        this.saving.set(false);
        this.formError.set(e?.error?.message ?? 'Save failed.');
      },
    });
  }

  deleteProject(): void {
    const id = this.projectId();
    if (!id || !confirm('Delete this project and all its buildings?')) {
      return;
    }
    this.api.deleteProject(id).subscribe({
      next: () => void this.router.navigate(['/admin/projects']),
      error: (e) => this.formError.set(e?.error?.message ?? 'Delete failed.'),
    });
  }

  saveBuilding(): void {
    const projectId = this.projectId();
    if (!projectId) {
      return;
    }
    this.savingBuilding.set(true);
    this.buildingError.set(null);
    const body = { name: this.buildingName, wing: this.buildingWing || undefined };
    const editId = this.editingBuildingId();
    const req = editId ? this.api.updateBuilding(editId, body) : this.api.createBuilding(projectId, body);
    req.subscribe({
      next: () => {
        this.savingBuilding.set(false);
        this.resetBuildingForm();
        this.loadProject(projectId);
      },
      error: (e) => {
        this.savingBuilding.set(false);
        this.buildingError.set(e?.error?.message ?? 'Building save failed.');
      },
    });
  }

  editBuilding(b: ApiBuildingDto): void {
    this.editingBuildingId.set(b.id);
    this.buildingName = b.name;
    this.buildingWing = b.wing ?? '';
  }

  removeBuilding(id: string): void {
    if (!confirm('Delete this building?')) {
      return;
    }
    this.api.deleteBuilding(id).subscribe({
      next: () => {
        const projectId = this.projectId();
        if (projectId) {
          this.loadProject(projectId);
        }
      },
      error: (e) => this.buildingError.set(e?.error?.message ?? 'Delete failed.'),
    });
  }

  resetBuildingForm(): void {
    this.editingBuildingId.set(null);
    this.buildingName = '';
    this.buildingWing = '';
  }
}