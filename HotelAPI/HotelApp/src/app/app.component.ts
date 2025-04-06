import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core'; 
 @Component({
  selector: 'app-root',
  standalone: true,
    templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  title = 'HotelApp';
  user : any ;
  constructor(private http: HttpClient) {  }
  ngOnInit(): void {
    this.http.get('http://localhost:5263/api/User/GetUsers').subscribe({
      next: response => {
        this.user = response;
        console.log(this.user);
      },
      error: error => {
        console.error('There was an error!', error);
      },
      complete: () => {
        console.log('Request completed');
      }
    });
  }

}
