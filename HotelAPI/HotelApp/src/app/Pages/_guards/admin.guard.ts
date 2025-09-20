import { CanActivateFn, Router } from '@angular/router';
import { AuthServiceService } from '../_service/auth-service.service';
import { inject } from '@angular/core';

export const adminGuard: CanActivateFn = (route, state) => {
   const authService = inject(AuthServiceService);
  const router = inject(Router);
  
  if (!authService.isLoggedIn()) {
    router.navigate(['/login']);
    return false;
  }
  debugger;
  
  if (!authService.isAdmin()) {
    router.navigate(['/unauthorized']);
    return false;
  }
  
  return true;
};
