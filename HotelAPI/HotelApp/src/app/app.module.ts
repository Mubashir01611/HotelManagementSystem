import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { RouterModule } from '@angular/router';
import { AppComponent } from './app.component'; // Import AppComponent
import { HttpClient, HttpClientModule } from '@angular/common/http';
 
@NgModule({
  declarations: [
    AppComponent 
   ],
  imports: [
    BrowserModule,
    RouterModule,
     
   // Add standalone components here
  ],
  providers: [],
  bootstrap: [AppComponent] // Bootstrap the root component
})
export class AppModule { }
