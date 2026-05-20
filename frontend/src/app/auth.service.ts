import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private _isAuthenticated$ = new BehaviorSubject<boolean | null>(null);
  readonly isAuthenticated$ = this._isAuthenticated$.asObservable();

  constructor() {
    this.checkSession();
  }

  private checkSession(): void {
    setTimeout(() => {
      const token = localStorage.getItem('auth_token');
      this._isAuthenticated$.next(!!token);
    }, 300);
  }

  login(token: string): void {
    localStorage.setItem('auth_token', token);
    this._isAuthenticated$.next(true);
  }

  logout(): void {
    localStorage.removeItem('auth_token');
    this._isAuthenticated$.next(false);
  }
}
