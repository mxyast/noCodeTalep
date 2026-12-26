import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { switchMap } from 'rxjs';
import { FormDefinitionService } from '../../core/services/form-definition.service';
import { SubmissionService } from '../../core/services/submission.service';
import { FormSummary } from '../../core/models/form-summary.model';
import { FormFieldSchema } from '../../core/models/form-field-schema.model';
import { DynamicForm } from '../../shared/dynamic-form/dynamic-form';

@Component({
  selector: 'app-request-editor',
  imports: [RouterLink, DynamicForm],
  templateUrl: './request-editor.html',
  styleUrl: './request-editor.scss'
})
export class RequestEditor implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly formService = inject(FormDefinitionService);
  private readonly submissionService = inject(SubmissionService);

  readonly submissionId = signal<string | null>(null);
  readonly isEditMode = signal(false);

  readonly forms = signal<FormSummary[]>([]);
  readonly selectedFormId = signal<string>('');
  readonly selectedFormName = signal<string>('');
  readonly fields = signal<FormFieldSchema[]>([]);
  readonly initialData = signal<Record<string, unknown>>({});

  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.submissionId.set(id);
      this.isEditMode.set(true);
      this.loadDraft(id);
    } else {
      this.loadActiveForms();
    }
  }

  onFormSelected(event: Event): void {
    const formId = (event.target as HTMLSelectElement).value;
    this.selectedFormId.set(formId);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    if (!formId) {
      this.fields.set([]);
      this.selectedFormName.set('');
      return;
    }

    this.loading.set(true);
    this.formService.getById(formId).subscribe({
      next: (form) => {
        this.selectedFormName.set(form.name);
        this.fields.set(form.fields);
        this.initialData.set({});
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Form şeması yüklenemedi.');
        this.loading.set(false);
      }
    });
  }

  handleSaveDraft(data: Record<string, unknown>): void {
    this.saving.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    const request$ = this.isEditMode()
      ? this.submissionService.updateDraft(this.submissionId()!, { data })
      : this.submissionService.create({
          formDefinitionId: this.selectedFormId(),
          data,
          saveAsDraft: true
        });

    request$.subscribe({
      next: (res) => {
        this.saving.set(false);
        this.successMessage.set(`Taslak kaydedildi. (ID: ${res.id})`);
        if (!this.isEditMode()) {
          this.router.navigate(['/requests', res.id, 'edit']);
        }
      },
      error: (err: HttpErrorResponse) => {
        this.saving.set(false);
        this.errorMessage.set(err.error?.detail ?? 'Taslak kaydedilemedi.');
      }
    });
  }

  handleSubmit(data: Record<string, unknown>): void {
    this.saving.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    const request$ = this.isEditMode()
      ? this.submissionService
          .updateDraft(this.submissionId()!, { data })
          .pipe(switchMap(() => this.submissionService.submit(this.submissionId()!)))
      : this.submissionService.create({
          formDefinitionId: this.selectedFormId(),
          data,
          saveAsDraft: false
        });

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.router.navigate(['/requests']);
      },
      error: (err: HttpErrorResponse) => {
        this.saving.set(false);
        this.errorMessage.set(err.error?.detail ?? 'Talep gönderilemedi.');
      }
    });
  }

  private loadActiveForms(): void {
    this.loading.set(true);
    this.formService.getAll().subscribe({
      next: (list) => {
        this.forms.set(list.filter((f) => f.isActive));
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Aktif formlar yüklenemedi.');
        this.loading.set(false);
      }
    });
  }

  private loadDraft(id: string): void {
    this.loading.set(true);
    this.submissionService.getById(id).subscribe({
      next: (sub) => {
        if (sub.status !== 'Draft') {
          this.errorMessage.set('Yalnızca Taslak durumundaki talepler düzenlenebilir.');
          this.loading.set(false);
          return;
        }
        this.selectedFormId.set(sub.formDefinitionId);
        this.selectedFormName.set(sub.formName);
        this.fields.set(sub.fields);
        this.initialData.set(sub.data ?? {});
        this.loading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.errorMessage.set(err.error?.detail ?? 'Taslak yüklenemedi.');
        this.loading.set(false);
      }
    });
  }
}