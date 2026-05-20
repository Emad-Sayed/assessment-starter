import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterLink, RouterOutlet],
  template: `
  <div class="container">
    <h2>Expense Assessment (Angular 17+)</h2>
    <div class="row">
      <a routerLink="/">Home</a>
      <a routerLink="/submit">Submit Expense</a>
      <a routerLink="/requests">Requests</a>
      <a routerLink="/logout">Logout</a>
    </div>
    <router-outlet />
  </div>
  `
})
export class AppComponent {}
