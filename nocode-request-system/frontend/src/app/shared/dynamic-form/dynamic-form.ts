import { Component, computed, effect, input, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, ValidatorFn, Validators } from '@angular/forms';
import { FormFieldSchema } from '../../core/models/form-field-schema.model';

@Component({
  selector: 'app-dynamic-form',
  imports: [ReactiveFormsModule],
  templateUrl: './dynamic-form.html',
  styleUrl: './dynamic-form.scss'
})
export class DynamicForm {
  readonly fields = input.required<FormFieldSchema[]>();
  readonly initialData = input<Record<string, unknown>>({});
  readonly saving = input<boolean>(false);
  readonly submitLabel = input<string>('Onaya Gönder');
  readonly showDraftButton = input<boolean>(true);

  readonly saveDraft = output<Record<string, unknown>>();
  readonly submitForm = output<Record<string, unknown>>();

  readonly sortedFields = computed(() =>
    [...this.fields()].sort((a, b) => a.order - b.order)
  );

  formGroup: FormGroup = new FormGroup({});

  constructor() {
    effect(() => {
      const fields = this.sortedFields();
      const initial = this.initialData();
      const controls: Record<string, FormControl> = {};

      for (const field of fields) {
        const validators: ValidatorFn[] = [];
        if (field.required) {
          validators.push(Validators.required);
        }

        const value = initial[field.key] ?? '';
        controls[field.key] = new FormControl(value, validators);
      }

      this.formGroup = new FormGroup(controls);
    });
  }

  onSaveDraft(): void {
    this.saveDraft.emit(this.buildPayload());
  }

  onSubmit(): void {
    if (this.formGroup.invalid) {
      this.formGroup.markAllAsTouched();
      return;
    }
    this.submitForm.emit(this.buildPayload());
  }

  getErrorMessage(key: string): string | null {
    const ctrl = this.formGroup.get(key);
    if (!ctrl || !ctrl.invalid || (!ctrl.touched && !ctrl.dirty)) {
      return null;
    }
    if (ctrl.hasError('required')) return 'Bu alan zorunludur.';
    return 'Geçersiz değer.';
  }

  private buildPayload(): Record<string, unknown> {
    const raw = this.formGroup.getRawValue();
    const payload: Record<string, unknown> = {};

    for (const field of this.sortedFields()) {
      const val = raw[field.key];

      if (val === '' || val === null || val === undefined) {
        payload[field.key] = null;
      } else if (field.type === 'number') {
        const num = Number(val);
        payload[field.key] = Number.isNaN(num) ? val : num;
      } else {
        payload[field.key] = val;
      }
    }

    return payload;
  }
}