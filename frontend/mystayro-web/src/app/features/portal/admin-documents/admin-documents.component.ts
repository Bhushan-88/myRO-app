import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MystayroApiService, ApiDocumentDto } from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
@Component({
  selector: 'app-admin-documents',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, RouterLink, DatePipe],
  template: `
    <app-page-header
      title="Document review"
      subtitle="MYR-129 / LEASE-003 — review uploads; download stored files when available."
    />

    @if (loadError()) {
      <p class="alert alert--error">{{ loadError() }}</p>
    }
    @if (items().length === 0) {
      <p class="empty">No documents awaiting review.</p>
    }
    <ul class="list">
      @for (d of items(); track d.id) {
        <li class="item">
          <strong>{{ d.documentType }}</strong> — {{ d.fileName }}
          <p class="meta">
            {{ d.contextLabel }} · {{ d.uploadedByName }} ({{ d.uploadedByRole }}) ·
            {{ d.createdAtUtc | date: 'short' }}
          </p>
          @if (actingId() === d.id && actionError()) {
            <p class="alert alert--error">{{ actionError() }}</p>
          }
          <div class="form-field">
            <label [for]="'remarks-' + d.id">Remarks (required on reject)</label>
            <textarea [id]="'remarks-' + d.id" rows="2" [(ngModel)]="remarksById[d.id]"></textarea>
          </div>
          <div class="actions">
            @if (d.fileStored) {
              <button type="button" class="btn-secondary" (click)="download(d.id, d.fileName)">Download</button>
            }
            <button type="button" class="btn-primary" style="width: auto" (click)="review(d.id, 'approve')">
              Approve
            </button>
            <button type="button" class="btn-secondary" (click)="review(d.id, 'reject')">Reject</button>
            @if (d.enquiryId) {
              <a [routerLink]="['/admin/enquiries/detail', d.enquiryId]">Open enquiry</a>
            }
          </div>
        </li>
      }
    </ul>
  `,
  styles: [
    `
      .list {
        list-style: none;
        padding: 0;
        margin: 0;
      }
      .item {
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        padding: var(--space-4);
        margin-bottom: var(--space-3);
        background: var(--color-surface);
        max-width: 640px;
      }
      .meta {
        font-size: var(--font-size-sm);
        color: var(--color-text-muted);
      }
      .actions {
        display: flex;
        flex-wrap: wrap;
        gap: var(--space-2);
        margin-top: var(--space-2);
        align-items: center;
      }
      .empty {
        color: var(--color-text-muted);
      }
    `,
  ],
})
export class AdminDocumentsComponent implements OnInit {
  private readonly api = inject(MystayroApiService);

  readonly items = signal<ApiDocumentDto[]>([]);
  readonly loadError = signal<string | null>(null);
  readonly actingId = signal<string | null>(null);
  readonly actionError = signal<string | null>(null);

  remarksById: Record<string, string> = {};

  ngOnInit(): void {
    this.refresh();
  }

  refresh(): void {
    this.api.getDocumentReviewQueue().subscribe({
      next: (list) => this.items.set(list),
      error: () => this.loadError.set('Could not load review queue.'),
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

  review(id: string, decision: 'approve' | 'reject'): void {
    const remarks = this.remarksById[id]?.trim();
    if (decision === 'reject' && !remarks) {
      this.actingId.set(id);
      this.actionError.set('Enter remarks for rejection.');
      return;
    }
    this.actingId.set(id);
    this.actionError.set(null);
    this.api.reviewDocument(id, decision, remarks).subscribe({
      next: () => this.refresh(),
      error: (e) => this.actionError.set(e?.error?.message ?? 'Review failed.'),
    });
  }
}