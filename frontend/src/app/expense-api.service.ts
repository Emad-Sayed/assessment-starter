import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Expense, SubmitExpenseRequest } from './api.types';

@Injectable({ providedIn: 'root' })
export class ExpenseApiService {
  private readonly apiBaseUrl = 'https://localhost:63829';
  private readonly approvalApiBaseUrl = 'https://localhost:7163';
  constructor(private http: HttpClient) {}

  list(status?: string): Observable<Expense[]> {
    const qs = status ? `?status=${encodeURIComponent(status)}` : '';
    return this.http.get<Expense[]>(`${this.apiBaseUrl}/api/expenses${qs}`);
  }

  submit(req: SubmitExpenseRequest,key: string): Observable<Expense> {
    const headers = { 'idempotency-key': key };
    return this.http.post<Expense>(`${this.apiBaseUrl}/api/expenses`, req, { headers });
  }
  approve(id: number): Observable<void> {
    return this.http.post<void>(`${this.approvalApiBaseUrl}/api/expenses/${id}/approve`, {});
  }
  reject(id: number): Observable<void> {
    return this.http.post<void>(`${this.approvalApiBaseUrl}/api/expenses/${id}/reject`, {});
  }
}
