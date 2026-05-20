import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class LoginServiceService {

  constructor() { }

  setToken(token: string): void {
    localStorage.setItem('authToken', token);
  }
  removeToken(): void {
    localStorage.removeItem('authToken');
  }
}
