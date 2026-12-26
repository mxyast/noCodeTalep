import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subject, debounceTime, distinctUntilChanged } from 'rxjs';
import { AuthService } from '../../core/services/auth.service';
import { FormDefinitionService } from '../../core/services/form-definition.service';
import { SubmissionService } from '../../core/services/submission.service';
import { FormSummary } from '../../core/models/form-summary.model';
import { SubmissionListItem } from '../../core/models/submission-list-item.model';
import { StatusBadge } from '../../shared/status-badge/status-badge';

@Component({
  selector: 'app-requests-list',
  imports: [RouterLink, DatePipe, FormsModule, StatusBadge],
  templateUrl: './requests-list.html',
  styleUrl: './requests-list.scss'
})
export class RequestsList implements OnInit {
  readonly auth = inject(AuthService);
  private readonly formService = inject(FormDefinitionService);
  private readonly submissionService = inject(SubmissionService);

  readonly submissions = signal<SubmissionListItem[]>([]);
  readonly forms = signal<FormSummary[]>([]);
  readonly loading = signal(true);
  readonly errorMessage = signal<string | null>(null);

  searchTerm = '';
  selectedFormId = '';
  selectedStatus = '';

  private readonly search$ = new Subject<string>();

  constructor() {
    this.search$
      .pipe(debounceTime(300), distinctUntilChanged(), takeUntilDestroyed())
      .subscribe(() => this.loadSubmissions());
  }

  ngOnInit(): void {
    this.formService.getAll().subscribe({
      next: (list) => this.forms.set(list)
    });
    this.loadSubmissions();
  }

  onSearchChange(value: string): void {
    this.searchTerm = value;
    this.search$.next(value);
  }

  onFilterChange(): void {
    this.loadSubmissions();
  }

  clearFilters(): void {
    this.searchTerm = '';
    this.selectedFormId = '';
    this.selectedStatus = '';
    this.loadSubmissions();
  }

  canEditDraft(item: SubmissionListItem): boolean {
    return item.status === 'Draft' && item.submittedByUserId === this.auth.user()?.id;
  }

  private loadSubmissions(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.submissionService
      .getList({
        search: this.searchTerm,
        formId: this.selectedFormId,
        status: this.selectedStatus
      })
      .subscribe({
        next: (data) => {
          this.submissions.set(data);
          this.loading.set(false);
        },
        error: () => {
          this.errorMessage.set('Talepler yüklenirken bir hata oluştu.');
          this.loading.set(false);
        }
      });
  }
}