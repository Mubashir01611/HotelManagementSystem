import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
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

  constructor(private authenticationService: AuthServiceService, private router: Router) { }

  onLogin() {
    this.authenticationService.login(this.loginModel).subscribe({
      next: (response: any) => {
        // it will display the response in the console
       // console.log("API Response", response);

        localStorage.setItem('id', JSON.stringify(response.data));
        this.router.navigateByUrl('/dashboard');
        
       // console.log(response);

      },
      
       
      error: error => console.error('Login Unsuccessfull', error),
    })

  }
}
