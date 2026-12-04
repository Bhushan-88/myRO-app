import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MystayroApiService, ApiDocumentDto, ApiPropertyDto } from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

const OWNER_DOC_TYPES = ['Property photo', 'Ownership proof', 'Society NOC'];

@Component({
  selector: 'app-owner-documents',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, StatusBadgeComponent],
  template: `
    <app-page-header
      title="Property uploads"
      subtitle="MYR-143 / PROP-005 — document metadata linked to your listings."
    />

    <section class="panel">
      <h2>Register document</h2>
      @if (formError()) {
        <p class="alert alert--error">{{ formError() }}</p>
      }
      @if (formOk()) {
        <p class="alert alert--info">Registered for MyStayRo review.</p>
      }
      <form class="form-grid" (ngSubmit)="register()">
        <div class="form-field">
          <label for="property">Property</label>
          <select id="property" name="property" [(ngModel)]="propertyId" required>
            <option value="">Select listing</option>
            @for (p of properties(); track p.id) {
              <option [value]="p.id">{{ p.projectName }} · {{ p.unit }} ({{ p.status }})</option>
            }
          </select>
        </div>
        <div class="form-field">
          <label for="type">Type</label>
          <select id="type" name="type" [(ngModel)]="documentType" required>
            @for (t of docTypes; track t) {
              <option [value]="t">{{ t }}</option>
            }
          </select>
        </div>
        <div class="form-field">
          <label for="file">File</label>
          <input
            id="file"
            name="file"
            type="file"
            accept=".pdf,.jpg,.jpeg,.png,.webp"
            (change)="onFile($event)"
            required
          />
        </div>
        <button type="submit" class="btn-primary" style="width: auto" [disabled]="saving() || !selectedFile">
          Upload
        </button>
      </form>
    </section>

    <h2 class="section-title">Your uploads</h2>
    @for (d of documents(); track d.id) {
      <article class="doc">
        <strong>{{ d.documentType }}</strong> — {{ d.fileName }}
        <p class="meta">{{ d.contextLabel }}</p>
        <app-status-badge [label]="d.reviewStatus" [tone]="d.reviewStatus === 'Approved' ? 'success' : 'warning'" />
      </article>
    }
  `,
  styles: [
    `
      .panel {
        max-width: 480px;
        padding: var(--space-5);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        margin-bottom: var(--space-5);
      }
      .form-grid {
        display: grid;
        gap: var(--space-3);
      }
      .meta {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      .doc {
        padding: var(--space-3) 0;
        border-bottom: 1px solid var(--color-border);
        max-width: 560px;
      }
    `,
  ],
})
export class OwnerDocumentsComponent implements OnInit {
  private readonly api = inject(MystayroApiService);

  readonly properties = signal<ApiPropertyDto[]>([]);
  readonly documents = signal<ApiDocumentDto[]>([]);
  readonly saving = signal(false);
  readonly formError = signal<string | null>(null);
  readonly formOk = signal(false);

  readonly docTypes = OWNER_DOC_TYPES;

  propertyId = '';
  documentType = OWNER_DOC_TYPES[0];
  selectedFile: File | null = null;

  ngOnInit(): void {
    this.api.getOwnerProperties().subscribe({ next: (p) => this.properties.set(p) });
    this.loadDocs();
  }

  loadDocs(): void {
    this.api.getDocuments().subscribe({ next: (d) => this.documents.set(d) });
  }

  onFile(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedFile = input.files?.[0] ?? null;
  }

  register(): void {
    if (!this.propertyId || !this.selectedFile) {
      return;
    }
    this.saving.set(true);
    this.formError.set(null);
    this.formOk.set(false);
    this.api
      .uploadDocument(this.selectedFile, this.documentType, { propertyId: this.propertyId })
      .subscribe({
        next: () => {
          this.saving.set(false);
          this.formOk.set(true);
          this.selectedFile = null;
          this.loadDocs();
        },
        error: (e) => {
          this.saving.set(false);
          this.formError.set(e?.error?.message ?? 'Failed.');
        },
      });
  }
}