import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faArrowLeft, faEye, faEyeSlash, faHotel } from '@fortawesome/free-solid-svg-icons';
import { AuthServiceService } from '../_service/auth-service.service';
import { apiError } from '../_service/admin.service';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
    FontAwesomeModule,
  ],
})
export class RegisterComponent {
  registerModel: any = {
    "fullName": "",
    "email": "",
    "password": "",
    "phoneNumber": "",
  };
  showPassword = false;
  loading = false;
  registerError = '';

  readonly faArrowLeft = faArrowLeft;
  readonly faEye = faEye;
  readonly faEyeSlash = faEyeSlash;
  readonly faHotel = faHotel;

  constructor(private authenticationService: AuthServiceService, private router: Router, private route: ActivatedRoute) { }

  togglePassword() {
    this.showPassword = !this.showPassword;
  }

  onRegister() {
    this.loading = true;
    this.registerError = '';

    this.authenticationService.register(this.registerModel).subscribe({
      next: (response: any) => {
        localStorage.setItem('token', response.token || response.data || response);
        const returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/home';

        this.router.navigateByUrl(returnUrl);
        this.loading = false;
      },
      error: error => {
        console.error('Registration failed', error);
        this.registerError = apiError(error, 'We could not create your account. Please try again.');
        this.loading = false;
      },
    });
  }
}
