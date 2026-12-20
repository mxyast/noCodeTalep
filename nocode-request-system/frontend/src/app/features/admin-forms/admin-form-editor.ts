import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormArray, FormBuilder, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { FormDefinitionService } from '../../core/services/form-definition.service';
import { FieldType } from '../../core/models/field-type.type';
import { FormFieldSchema } from '../../core/models/form-field-schema.model';

type FieldFormGroup = FormGroup<{
  key: FormControl<string>;
  label: FormControl<string>;
  type: FormControl<FieldType>;
  required: FormControl<boolean>;
  optionsText: FormControl<string>;
}>;

@Component({
  selector: 'app-admin-form-editor',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './admin-form-editor.html',
  styleUrl: './admin-form-editor.scss'
})
export class AdminFormEditor implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly formService = inject(FormDefinitionService);

  readonly formId = signal<string | null>(null);
  readonly isEditMode = signal(false);
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(200)]],
    description: [''],
    isActive: [true],
    fields: this.fb.array<FieldFormGroup>([])
  });

  get fieldsArray(): FormArray<FieldFormGroup> {
    return this.form.controls.fields;
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.formId.set(id);
      this.isEditMode.set(true);
      this.loadForm(id);
    } else {
      this.addField(); // Yeni formda 1 boş alan satırı ile başla
    }
  }

  addField(existing?: FormFieldSchema): void {
    const group: FieldFormGroup = this.fb.nonNullable.group({
      key: [existing?.key ?? '', [Validators.required]],
      label: [existing?.label ?? '', [Validators.required]],
      type: [existing?.type ?? ('text' as FieldType), [Validators.required]],
      required: [existing?.required ?? false],
      optionsText: [existing?.options?.join(', ') ?? '']
    });
    this.fieldsArray.push(group);
  }

  removeField(index: number): void {
    if (this.fieldsArray.length > 1) {
      this.fieldsArray.removeAt(index);
    }
  }

  moveField(index: number, direction: -1 | 1): void {
    const target = index + direction;
    if (target < 0 || target >= this.fieldsArray.length) return;
    const ctrl = this.fieldsArray.at(index);
    this.fieldsArray.removeAt(index);
    this.fieldsArray.insert(target, ctrl);
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.errorMessage.set('Lütfen zorunlu form ve alan bilgilerini doldurun.');
      return;
    }

    const raw = this.form.getRawValue();
    const fields: FormFieldSchema[] = raw.fields.map((f, index) => ({
      key: f.key.trim(),
      label: f.label.trim(),
      type: f.type,
      required: f.required,
      options:
        f.type === 'select'
          ? f.optionsText.split(',').map((o) => o.trim()).filter(Boolean)
          : null,
      order: index + 1
    }));

    const payload = {
      name: raw.name.trim(),
      description: raw.description.trim() || null,
      isActive: raw.isActive,
      fields
    };

    this.saving.set(true);
    this.errorMessage.set(null);

    const request$ = this.isEditMode()
      ? this.formService.update(this.formId()!, payload)
      : this.formService.create(payload);

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.router.navigate(['/admin/forms']);
      },
      error: (err: HttpErrorResponse) => {
        this.saving.set(false);
        this.errorMessage.set(err.error?.detail ?? 'Form kaydedilirken bir hata oluştu.');
      }
    });
  }

  private loadForm(id: string): void {
    this.loading.set(true);
    this.formService.getById(id).subscribe({
      next: (data) => {
        this.form.patchValue({
          name: data.name,
          description: data.description ?? '',
          isActive: data.isActive
        });
        this.fieldsArray.clear();
        data.fields.forEach((f) => this.addField(f));
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Form bilgisi yüklenemedi.');
        this.loading.set(false);
      }
    });
  }
}