import { Component, inject } from '@angular/core';
import { AuthService } from '../auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'logout',
  standalone: true,
  imports: [],
  templateUrl: './logout.component.html',
  styleUrl: './logout.component.css'
})
export class LogoutComponent {
  private auth = inject(AuthService);
  private router = inject(Router);

  constructor() { 
    this.auth.logout();
    this.router.navigate(['/']);
  }
}
