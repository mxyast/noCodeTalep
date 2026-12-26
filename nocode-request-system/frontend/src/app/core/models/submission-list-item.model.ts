import { SubmissionStatus } from './submission-status.type';

export interface SubmissionListItem {
  id: string;
  formDefinitionId: string;
  formName: string;
  submittedByUserId: string;
  submittedByName: string;
  status: SubmissionStatus;
  createdAt: string;
  updatedAt: string;
  submittedAt?: string | null;
}