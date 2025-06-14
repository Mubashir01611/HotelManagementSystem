import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { AuthServiceService } from '../service/auth-service.service';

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
    "userEmail": "",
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
        // it will display the response in the console
        // console.log("API Response", response);


        // Store the user ID or token in localStorage
        localStorage.setItem('token', response.token);
        // Get the returnUrl from query parameters or default to '/home'
        const returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/home';

        this.router.navigateByUrl(returnUrl);

        // console.log(response);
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
