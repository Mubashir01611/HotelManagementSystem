import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { AuthServiceService } from '../_service/auth-service.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
  ],

})
export class LoginComponent {

  loginModel: any = {
    "userName": "",
    "userPassword": ""
  };
  showPassword = false;
    loading = false;
  loginError = false;
  constructor(
    private authenticationService: AuthServiceService,
    private router: Router,
    private route: ActivatedRoute
  ) { }


  togglePassword() {
    this.showPassword = !this.showPassword;
  }

  onLogin() {
    this.loading = true;
    this.loginError = false;
    this.authenticationService.login(this.loginModel).subscribe({
      next: (response: any) => {
        
        if (response) {
          localStorage.setItem('token', response.token);
        }
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
        const fallback = this.authenticationService.isAdmin() ? '/admin' : '/home';
        this.router.navigateByUrl(returnUrl?.startsWith('/') ? returnUrl : fallback);
        
        this.loading = false;
      },


      error: error => {
        console.error('Login Unsuccessfull', error)

        this.loginError = true;
        this.loading = false;
      },
    })

  }
}
