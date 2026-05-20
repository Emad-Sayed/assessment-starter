import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `<form [formGroup]="loginForm" (submit)="login()">
  <label for="username">Username:</label>
  <input type="text" id="username" name="username" formControlName="username"><br><br>
  <label for="password">Password:</label>
  <input type="password" id="password" name="password" formControlName="password"><br><br>
  <input type="submit" value="Login">
</form>`
})
export class LoginComponent {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  loginForm = this.fb.group({
    username: [''],
    password: ['']
  });
  login(): void {
    const { username, password } = this.loginForm.value;
    // Implement login logic here, e.g., call an authentication service
    console.log('Logging in with', username, password);
    if(username === 'admin' && password === 'password') {
      localStorage.setItem('authToken', 'dummy-token');
      this.router.navigate(['/requests']);
    } else {
      alert('Invalid credentials');
    }

  }
}
