import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MystayroApiService, ApiDocumentDto, ApiEnquiryDto } from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

const TENANT_DOC_TYPES = ['ID Proof', 'Address Proof', 'Income Proof'];

@Component({
  selector: 'app-tenant-documents',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, StatusBadgeComponent],
  template: `
    <app-page-header
      title="My documents"
      subtitle="MYR-315 / TEN-155 — secure upload (PDF/PNG/JPG, max 10 MB); Admin reviews in queue."
    />

    <section class="panel">
      <h2>Register upload</h2>
      @if (formError()) {
        <p class="alert alert--error">{{ formError() }}</p>
      }
      @if (formOk()) {
        <p class="alert alert--info">Document registered for review.</p>
      }
      <form class="form-grid" (ngSubmit)="register()">
        <div class="form-field">
          <label for="enquiry">Enquiry</label>
          <select id="enquiry" name="enquiry" [(ngModel)]="enquiryId" required>
            <option value="">Select enquiry</option>
            @for (e of enquiries(); track e.id) {
              <option [value]="e.id">{{ e.propertyLabel }} — {{ e.status }}</option>
            }
          </select>
        </div>
        <div class="form-field">
          <label for="type">Document type</label>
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
          {{ saving() ? 'Uploading…' : 'Upload document' }}
        </button>
      </form>
    </section>

    <h2 class="section-title">Your documents</h2>
  @for (d of documents(); track d.id) {
    <article class="doc">
      <strong>{{ d.documentType }}</strong> — {{ d.fileName }}
      <p class="meta">{{ d.contextLabel }}</p>
      <app-status-badge [label]="d.reviewStatus" [tone]="statusTone(d.reviewStatus)" />
      @if (d.reviewRemarks) {
        <p class="meta">Admin: {{ d.reviewRemarks }}</p>
      }
      @if (d.fileStored) {
        <button type="button" class="btn-secondary" (click)="download(d.id, d.fileName)">Download</button>
      }
    </article>
  }
  `,
  styles: [
    `
      .panel {
        background: var(--color-surface);
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-5);
        margin-bottom: var(--space-5);
        max-width: 480px;
      }
      .form-grid {
        display: grid;
        gap: var(--space-3);
      }
      .hint,
      .meta {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      .doc {
        border-bottom: 1px solid var(--color-border);
        padding: var(--space-3) 0;
        max-width: 560px;
      }
    `,
  ],
})
export class TenantDocumentsComponent implements OnInit {
  private readonly api = inject(MystayroApiService);

  readonly enquiries = signal<ApiEnquiryDto[]>([]);
  readonly documents = signal<ApiDocumentDto[]>([]);
  readonly saving = signal(false);
  readonly formError = signal<string | null>(null);
  readonly formOk = signal(false);

  readonly docTypes = TENANT_DOC_TYPES;

  enquiryId = '';
  documentType = TENANT_DOC_TYPES[0];
  selectedFile: File | null = null;

  ngOnInit(): void {
    this.api.getEnquiries().subscribe({ next: (e) => this.enquiries.set(e) });
    this.loadDocuments();
  }

  loadDocuments(): void {
    this.api.getDocuments().subscribe({ next: (d) => this.documents.set(d) });
  }

  onFile(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedFile = input.files?.[0] ?? null;
  }

  register(): void {
    if (!this.enquiryId) {
      this.formError.set('Select an enquiry.');
      return;
    }
    if (!this.selectedFile) {
      this.formError.set('Choose a file to upload.');
      return;
    }
    this.saving.set(true);
    this.formError.set(null);
    this.formOk.set(false);
    this.api
      .uploadDocument(this.selectedFile, this.documentType, { enquiryId: this.enquiryId })
      .subscribe({
        next: () => {
          this.saving.set(false);
          this.formOk.set(true);
          this.selectedFile = null;
          this.loadDocuments();
        },
        error: (e) => {
          this.saving.set(false);
          this.formError.set(e?.error?.message ?? 'Register failed.');
        },
      });
  }

  download(id: string, fileName: string): void {
    this.api.downloadDocument(id).subscribe({
      next: (blob) => {
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = fileName;
        a.click();
        URL.revokeObjectURL(url);
      },
    });
  }

  statusTone(status: string): 'success' | 'warning' | 'danger' | 'info' {
    if (status === 'Approved') {
      return 'success';
    }
    if (status === 'Rejected') {
      return 'danger';
    }
    return 'warning';
  }
}