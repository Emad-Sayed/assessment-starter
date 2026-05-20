import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map, take } from 'rxjs/operators';
import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const loginService = inject(AuthService);

  return auth.isAuthenticated$.pipe(
    take(1),
    map(isAuth => {
      let token = localStorage.getItem('authToken');
      if (token) return true;
      router.navigate(['/']);
      return false;
    })
  );
};
