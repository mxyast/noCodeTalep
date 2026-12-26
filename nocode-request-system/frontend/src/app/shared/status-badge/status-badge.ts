import { Component, input } from '@angular/core';

@Component({
  selector: 'app-status-badge',
  template: `
    @switch (status()) {
      @case ('Draft') { <span class="badge draft">Taslak</span> }
      @case ('PendingApproval') { <span class="badge pending">Onay Bekliyor</span> }
      @case ('Approved') { <span class="badge approved">Onaylandı</span> }
      @case ('Rejected') { <span class="badge rejected">Reddedildi</span> }
      @default { <span class="badge draft">{{ status() }}</span> }
    }
  `,
  styles: `
    .badge {
      display: inline-block;
      padding: 0.25rem 0.65rem;
      border-radius: 999px;
      font-size: 0.78rem;
      font-weight: 600;
      white-space: nowrap;
    }
    .draft { background: #e2e8f0; color: #334155; }
    .pending { background: #fef3c7; color: #92400e; }
    .approved { background: #dcfce7; color: #166534; }
    .rejected { background: #fee2e2; color: #991b1b; }
  `
})
export class StatusBadge {
  readonly status = input.required<string>();
}