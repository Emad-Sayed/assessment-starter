import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private _isAuthenticated$ = new BehaviorSubject<boolean | null>(null);
  readonly isAuthenticated$ = this._isAuthenticated$.asObservable();
  private readonly apiBaseUrl = 'https://localhost:7137';

  constructor(private http: HttpClient) {
    this.checkSession();
  }

  private checkSession(): void {
    setTimeout(() => {
      const token = localStorage.getItem('auth_token');
      this._isAuthenticated$.next(!!token);
    }, 300);
  }

  login(username: string, password: string): Observable<string> {
    return this.http.post<string>(`${this.apiBaseUrl}/auth`, { username, password });
  }

  setToken(token: string): void {
    localStorage.setItem('auth_token', token);
    this._isAuthenticated$.next(true);
  }
  logout(): void {
    localStorage.removeItem('auth_token');
    this._isAuthenticated$.next(false);
  }
}
