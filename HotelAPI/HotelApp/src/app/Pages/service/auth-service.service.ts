import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AuthServiceService {

private  apiEndpoint = 'http://localhost:5263/api/';

  constructor(private http: HttpClient) { }

  // Method to login user
  // It takes a login object as a parameter and returns an observable of the HTTP POST request
  login(loginObject: any) {
    return this.http.post(this.apiEndpoint + 'User/UserLogin', loginObject);
  }
}
