import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../auth.service';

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
  private auth = inject(AuthService);
  loginForm = this.fb.group({
    username: [''],
    password: ['']
  });
  login(): void {
    const { username, password } = this.loginForm.value;
    // if username not equal admin and password admin alert
    if (username !== 'admin' || password !== 'admin') {
      alert('Invalid username or password');
      return;
    }
    this.auth.login(username, password).subscribe(data=>{
      this.auth.setToken(data);
      this.router.navigate(['/submit']);
    });

  }
}
