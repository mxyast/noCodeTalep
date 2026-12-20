import { FormFieldSchema } from './form-field-schema.model';

export interface FormDetail {
  id: string;
  name: string;
  description?: string | null;
  isActive: boolean;
  fields: FormFieldSchema[];
  createdAt: string;
  updatedAt: string;
}