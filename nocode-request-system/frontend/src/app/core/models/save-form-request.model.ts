import { FormFieldSchema } from './form-field-schema.model';

export interface SaveFormRequest {
    name: string;
    description?: string | null;
    isActive: boolean;
    fields: FormFieldSchema[];
}