import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faEnvelope, faHotel } from '@fortawesome/free-solid-svg-icons';
import { HOTEL_CONTACT_EMAIL, hotelMailto } from '../../shared/hotel-contact';

@Component({
  selector: 'app-footer',
  imports: [RouterModule, FontAwesomeModule],
  templateUrl: './footer.component.html',
  styleUrl: './footer.component.css'
})
export class FooterComponent {
  readonly faHotel = faHotel;
  readonly faEnvelope = faEnvelope;
  readonly contactEmail = HOTEL_CONTACT_EMAIL;
  readonly contactLink = hotelMailto();
  readonly year = new Date().getFullYear();
}
