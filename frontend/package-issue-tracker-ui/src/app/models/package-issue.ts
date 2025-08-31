export interface PackageIssue {
  id?: number;
  trackingId: string;
  description: string;
  status: string;
  aiSuggestion?: string;
  createdAt?: Date;
}
