import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PackageIssue } from '../models/package-issue';

@Injectable({
  providedIn: 'root'
})
export class PackageIssueService {
  private apiUrl = '/api/packageissues';

  constructor(private http: HttpClient) { }

  getIssues(): Observable<PackageIssue[]> {
    return this.http.get<PackageIssue[]>(this.apiUrl);
  }

  getIssue(id: number): Observable<PackageIssue> {
    return this.http.get<PackageIssue>(`${this.apiUrl}/${id}`);
  }

  createIssue(issue: PackageIssue): Observable<PackageIssue> {
    return this.http.post<PackageIssue>(this.apiUrl, issue);
  }

  updateIssue(issue: PackageIssue): Observable<PackageIssue> {
    return this.http.put<PackageIssue>(`${this.apiUrl}/${issue.id}`, issue);
  }

  deleteIssue(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  getAiSuggestion(id: number): Observable<{ suggestion: string }> {
    return this.http.post<{ suggestion: string }>(`${this.apiUrl}/${id}/ai-suggest`, {});
  }

  getStatistics(): Observable<any> {
    return this.http.get<any>('/api/packageissues/statistics');
  }
}
