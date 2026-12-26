import { FormFieldSchema } from './form-field-schema.model';
import { SubmissionHistoryItem } from './submission-history-item.model';
import { SubmissionStatus } from './submission-status.type';

export interface SubmissionDetail {
  id: string;
  formDefinitionId: string;
  formName: string;
  submittedByUserId: string;
  submittedByName: string;
  status: SubmissionStatus;
  data: Record<string, unknown>;
  fields: FormFieldSchema[];
  createdAt: string;
  updatedAt: string;
  submittedAt?: string | null;
  histories: SubmissionHistoryItem[];
}