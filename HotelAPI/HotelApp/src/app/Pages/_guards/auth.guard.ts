import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthServiceService } from '../_service/auth-service.service';

// Lets signed-in users through. A missing token goes to sign in; an expired one is cleared
// first so the sign-in page can say the session expired.
export const authGuard: CanActivateFn = (route, state) => {
  const auth = inject(AuthServiceService);
  const router = inject(Router);

  if (auth.isLoggedIn()) {
    return true;
  }
  if (auth.hasStaleToken()) {
    auth.expireSession(state.url);
    return false;
  }
  router.navigate(['/login'], { queryParams: { returnUrl: state.url } });
  return false;
};
