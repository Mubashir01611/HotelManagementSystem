import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthServiceService } from '../service/auth-service.service';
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

  constructor(private authenticationService: AuthServiceService, private route: Router) { }


  onRegister() {
    debugger;
  
      this.authenticationService.register(this.registerModel).subscribe({
        next: (response: any) => {
          localStorage.setItem('id', JSON.stringify(response.data));
          this.route.navigateByUrl('/dashboard');
          console.log(response);
        },
        error: error => console.error('Registration Unsuccessful', error),
      });
    }  
  }

 


