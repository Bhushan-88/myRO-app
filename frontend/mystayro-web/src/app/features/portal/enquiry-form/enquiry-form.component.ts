import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MockDataService } from '../../../core/services/mock-data.service';
import { MystayroApiService, ApiPropertyDto } from '../../../core/services/mystayro-api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-enquiry-form',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, RouterLink],
  template: `
    <app-page-header title="Property enquiry" subtitle="TEN-004 — submits to API when signed in as tenant." />
    @if (property()) {
      <p>
        <strong>{{ property()!.projectName }}</strong> — {{ property()!.building }} · {{ property()!.unit }}
      </p>
      <form class="form-block" (ngSubmit)="submit()">
        <div class="form-field">
          <label for="message">Message</label>
          <textarea id="message" name="message" rows="4" [(ngModel)]="message"></textarea>
        </div>
        <button type="submit" class="btn-primary" style="width: auto" [disabled]="saving()">
          {{ saving() ? 'Submitting…' : 'Submit enquiry' }}
        </button>
      </form>
      @if (success()) {
        <div class="alert alert--info" role="status">Enquiry saved via API (status: New).</div>
        <a routerLink="/tenant/enquiries">View my enquiries</a>
      }
      @if (error()) {
        <div class="alert alert--error">{{ error() }}</div>
      }
    } @else {
      <p>Property not found.</p>
    }
  `,
  styles: [
    `
      .form-block {
        max-width: 480px;
      }
    `,
  ],
})
export class EnquiryFormComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly data = inject(MockDataService);
  private readonly api = inject(MystayroApiService);

  readonly property = signal<ApiPropertyDto | null>(null);
  message = 'Interested in scheduling a visit.';
  readonly success = signal(false);
  readonly error = signal<string | null>(null);
  readonly saving = signal(false);

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      return;
    }
    this.api.getProperty(id).subscribe({
      next: (p) => this.property.set(p),
      error: () => {
        const mock = this.data.properties.find((x) => x.id === id);
        if (mock) {
          this.property.set({
            id: mock.id,
            projectName: mock.projectName,
            building: mock.building,
            unit: mock.unit,
            type: mock.type,
            sizeSqFt: mock.sizeSqFt,
            furnishing: mock.furnishing,
            rent: mock.rent,
            status: mock.status,
          });
        }
      },
    });
  }

  submit(): void {
    const prop = this.property();
    if (!prop) {
      return;
    }
    this.saving.set(true);
    this.error.set(null);
    this.api.createEnquiry(prop.id, this.message).subscribe({
      next: () => {
        this.success.set(true);
        this.saving.set(false);
      },
      error: (err) => {
        this.saving.set(false);
        const msg =
          err?.error?.message ??
          'Could not submit (sign in as tenant@demo.com and ensure API is running).';
        this.error.set(msg);
      },
    });
  }
}