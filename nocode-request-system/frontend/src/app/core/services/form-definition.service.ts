import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { FormSummary } from '../models/form-summary.model';
import { FormDetail } from '../models/form-detail.model';
import { SaveFormRequest } from '../models/save-form-request.model';

@Injectable({ providedIn: 'root' })
export class FormDefinitionService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/forms';

  getAll(): Observable<FormSummary[]> {
    return this.http.get<FormSummary[]>(this.baseUrl);
  }

  getById(id: string): Observable<FormDetail> {
    return this.http.get<FormDetail>(`${this.baseUrl}/${id}`);
  }

  create(payload: SaveFormRequest): Observable<FormDetail> {
    return this.http.post<FormDetail>(this.baseUrl, payload);
  }

  update(id: string, payload: SaveFormRequest): Observable<FormDetail> {
    return this.http.put<FormDetail>(`${this.baseUrl}/${id}`, payload);
  }
}