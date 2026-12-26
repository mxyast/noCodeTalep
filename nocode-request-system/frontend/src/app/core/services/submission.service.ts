import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { SubmissionDetail } from '../models/submission-detail.model';
import { CreateSubmissionRequest } from '../models/create-submission-request.model';
import { UpdateSubmissionRequest } from '../models/update-submission-request.model';
import { SubmissionListItem } from '../models/submission-list-item.model';
import { SubmissionFilter } from '../models/submission-filter.model';
import { ApprovalDecisionRequest } from '../models/approval-decision-request.model';

@Injectable({ providedIn: 'root' })
export class SubmissionService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/submissions';

  getById(id: string): Observable<SubmissionDetail> {
    return this.http.get<SubmissionDetail>(`${this.baseUrl}/${id}`);
  }

  create(payload: CreateSubmissionRequest): Observable<SubmissionDetail> {
    return this.http.post<SubmissionDetail>(this.baseUrl, payload);
  }

  updateDraft(id: string, payload: UpdateSubmissionRequest): Observable<SubmissionDetail> {
    return this.http.put<SubmissionDetail>(`${this.baseUrl}/${id}`, payload);
  }

  submit(id: string): Observable<SubmissionDetail> {
    return this.http.post<SubmissionDetail>(`${this.baseUrl}/${id}/submit`, {});
  }
    getList(filter: SubmissionFilter = {}): Observable<SubmissionListItem[]> {
    let params = new HttpParams();
    if (filter.search?.trim()) params = params.set('search', filter.search.trim());
    if (filter.formId) params = params.set('formId', filter.formId);
    if (filter.status) params = params.set('status', filter.status);

    return this.http.get<SubmissionListItem[]>(this.baseUrl, { params });
  }

  approve(id: string, payload: ApprovalDecisionRequest): Observable<SubmissionDetail> {
    return this.http.post<SubmissionDetail>(`${this.baseUrl}/${id}/approve`, payload);
  }

  reject(id: string, payload: ApprovalDecisionRequest): Observable<SubmissionDetail> {
    return this.http.post<SubmissionDetail>(`${this.baseUrl}/${id}/reject`, payload);
  }
}