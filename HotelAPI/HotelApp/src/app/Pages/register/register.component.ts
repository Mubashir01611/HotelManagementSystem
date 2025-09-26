import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { AuthServiceService } from '../_service/auth-service.service';
import { error } from 'node:console';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
  imports: [
    CommonModule,
    FormsModule,
    RouterModule
  ],
})
export class RegisterComponent {
  registerModel: any = {
    "fullName": "",
    "email": "",
    "password": "",
    "role": 2,
    "phoneNumber": "",
  };
  showPassword = false;
  loading = false;
  registerError = false;
  constructor(private authenticationService: AuthServiceService, private router: Router, private route: ActivatedRoute) { }

  togglePassword() {
    this.showPassword = !this.showPassword;
  }

  onRegister() {
    this.loading = true;
    this.registerError = false;

    debugger
    this.authenticationService.register(this.registerModel).subscribe({

      next: (response: any) => {

        console.log('Registration response:', response);
  localStorage.setItem('token', response.token || response.data || response);
        const returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/home';

        this.router.navigateByUrl(returnUrl);
        this.loading = false;
      },


      error: error => {
        console.error('Registration Unsuccessfull', error)

        this.registerError = true;
        this.loading = false;
      },
    });
  }
}




