import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { JwtHelperService } from '@auth0/angular-jwt';


@Injectable({
  providedIn: 'root'
})
export class AuthServiceService {
  private jwtHelper = new JwtHelperService();

  private apiEndpoint = environment.apiUrl;

  constructor(
    private http: HttpClient,
    private router: Router
  ) { }


  login(loginObject: any) {
    return this.http.post(this.apiEndpoint + 'User/UserLogin', loginObject);
  }

  register(registerObject: any) {
    return this.http.post(this.apiEndpoint + 'User/RegisterUser', registerObject);
  }

  isLoggedIn(): boolean {
    const token = localStorage.getItem('token');
    if (!token || token === 'null' || token === 'undefined') return false;
    try {
      return !this.jwtHelper.isTokenExpired(token);
    } catch {
      return false; // malformed token
    }
  }

  /** True when a token is stored but no longer valid (expired or malformed). */
  hasStaleToken(): boolean {
    return !!localStorage.getItem('token') && !this.isLoggedIn();
  }

  /** Drops an expired session and sends the user to sign in, returning them to `returnUrl` afterwards. */
  expireSession(returnUrl: string): void {
    localStorage.removeItem('token');
    this.router.navigate(['/login'], { queryParams: { returnUrl, expired: 1 } });
  }

  getDecodedToken(): any {
    const token = localStorage.getItem('token');
    if (token && !this.jwtHelper.isTokenExpired(token)) {
      return this.jwtHelper.decodeToken(token);
    }
    return null;
  }
  /*
  getUserRole(): string | null {
    const decodedToken = this.getDecodedToken();
    console.log('Full decoded token:', decodedToken); // Debug ke liye
    
    // Try different possible role keys
    return decodedToken ? 
           decodedToken['role'] || // Simple role key
           decodedToken['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || 
           null : null;
}
  */

  getUserRole(): string | null {
    const decodedToken = this.getDecodedToken();
    return decodedToken?.['role']
      || decodedToken?.['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
      || null;
  }
  isAdmin(): boolean {
    const role = this.getUserRole();
    return role === "Admin";
  }

  getUserPayload(): any {
    const token = localStorage.getItem('token');
    if (token) {
      try {
        return JSON.parse(atob(token.split('.')[1]));
      } catch (e) {
        console.error('Error decoding token', e);
        return null;
      }
    }
    return null;
  }

  logout(): void {
    localStorage.removeItem('token');
    this.router.navigate(['/login']);
  }
}

