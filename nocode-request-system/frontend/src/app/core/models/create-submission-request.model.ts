export interface CreateSubmissionRequest {
  formDefinitionId: string;
  data: Record<string, unknown>;
  saveAsDraft: boolean;
}