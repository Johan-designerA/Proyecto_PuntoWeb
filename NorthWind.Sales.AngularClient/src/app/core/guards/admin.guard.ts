import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map } from 'rxjs';

import { AuthService } from '../services/auth.service';

export const adminGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated()) {
    return router.createUrlTree(['/login']);
  }

  if (authService.currentUser()) {
    return authService.isAdmin() ? true : router.createUrlTree(['/app/sales']);
  }

  return authService.refreshCurrentUser().pipe(
    map((user) =>
      user && (user.role === 'Administrador' || user.role === 'Administrator')
        ? true
        : router.createUrlTree(['/app/sales'])),
  );
};
