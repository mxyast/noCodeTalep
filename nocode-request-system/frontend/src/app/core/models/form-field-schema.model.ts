import { FieldType } from './field-type.type';

export interface FormFieldSchema {
  key: string;
  label: string;
  type: FieldType;
  required: boolean;
  options?: string[] | null;
  order: number;
}