import { CanActivateFn ,Router} from '@angular/router';
import { inject } from '@angular/core'; 

// This guard checks if the user is authenticated before allowing access to certain routes
// If the user is not authenticated, they are redirected to the login page
export const authGuard: CanActivateFn = (route, state) => {
 const isLoggedIn = !!localStorage.getItem('token'); // Check if user is logged in
  const router = inject(Router); // Inject the Router service
  console.log('AuthGuard: isLoggedIn =', isLoggedIn);
if (!isLoggedIn) {
    console.log('AuthGuard: Redirecting to login');
    try {
      router.navigate(['/login'], { queryParams: { returnUrl: state.url } });
    } catch (error) {
      console.error('AuthGuard: Error during redirection', error);
    }
    return false;
  }
  console.log('AuthGuard: Access granted');

  return true; // Allow access if authenticated
};
