export interface FormSummary {
  id: string;
  name: string;
  description?: string | null;
  isActive: boolean;
  fieldCount: number;
  createdAt: string;
  updatedAt: string;
}