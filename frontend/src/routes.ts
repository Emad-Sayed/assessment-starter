import { Routes } from '@angular/router';
import { HomeComponent } from './app/home.component';
import { SubmitExpenseComponent } from './app/submit-expense.component';
import { RequestsComponent } from './app/requests.component';
import { authGuard } from './app/auth.guard';
import { LoginComponent } from './app/login/login.component';

export const routes: Routes = [
  { path: '', component: LoginComponent },
  {path :'logout', component:Logou},
  { path: 'submit', component: SubmitExpenseComponent, canActivate: [authGuard] },
  { path: 'requests', component: RequestsComponent, canActivate: [authGuard] },
  { path: '**', redirectTo: '' }
];
