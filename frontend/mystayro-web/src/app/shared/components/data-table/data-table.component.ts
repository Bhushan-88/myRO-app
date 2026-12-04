import { Component, Input } from '@angular/core';
export interface TableColumn {
  key: string;
  header: string;
}

@Component({
  selector: 'app-data-table',
  standalone: true,
  template: `
  <div class="table-wrap">
    <table>
      <thead>
        <tr>
          @for (col of columns; track col.key) {
            <th scope="col">{{ col.header }}</th>
          }
        </tr>
      </thead>
      <tbody>
        @if (rows.length === 0) {
          <tr>
            <td [attr.colspan]="columns.length" class="empty">{{ emptyMessage }}</td>
          </tr>
        } @else {
          @for (row of rows; track trackRow(row)) {
            <tr>
              @for (col of columns; track col.key) {
                <td>{{ row[col.key] }}</td>
              }
            </tr>
          }
        }
      </tbody>
    </table>
  </div>
  `,
  styles: [
    `
      .table-wrap {
        overflow-x: auto;
        border: 1px solid var(--color-border);
        border-radius: var(--radius-md);
        background: var(--color-surface);
      }
      table {
        width: 100%;
        border-collapse: collapse;
        font-size: var(--font-size-sm);
      }
      th,
      td {
        padding: var(--space-3) var(--space-4);
        text-align: left;
        border-bottom: 1px solid var(--color-border);
      }
      th {
        background: var(--color-bg);
        font-weight: 600;
        color: var(--color-text-muted);
      }
      tr:last-child td {
        border-bottom: none;
      }
      .empty {
        text-align: center;
        color: var(--color-text-muted);
        padding: var(--space-6);
      }
    `,
  ],
})
export class DataTableComponent {
  @Input({ required: true }) columns: TableColumn[] = [];
  @Input({ required: true }) rows: Record<string, string | number>[] = [];
  @Input() emptyMessage = 'No records yet.';
  @Input() trackKey = 'id';

  trackRow(row: Record<string, string | number>): string | number {
    return row[this.trackKey] ?? JSON.stringify(row);
  }
}