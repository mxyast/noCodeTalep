export interface SubmissionHistoryItem {
  id: string;
  actorName: string;
  action: string;
  fromStatus?: string | null;
  toStatus: string;
  comment?: string | null;
  createdAt: string;
}