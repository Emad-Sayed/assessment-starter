import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Expense, SubmitExpenseRequest } from './api.types';

@Injectable({ providedIn: 'root' })
export class ExpenseApiService {
  constructor(private http: HttpClient) {}

  list(status?: string): Observable<Expense[]> {
    const qs = status ? `?status=${encodeURIComponent(status)}` : '';
    return this.http.get<Expense[]>(`/api/expenses${qs}`);
  }

  submit(req: SubmitExpenseRequest): Observable<Expense> {
    return this.http.post<Expense>(`/api/expenses`, req);
  }
}
