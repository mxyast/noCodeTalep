import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { SubmissionDetail } from '../models/submission-detail.model';
import { CreateSubmissionRequest } from '../models/create-submission-request.model';
import { UpdateSubmissionRequest } from '../models/update-submission-request.model';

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
}