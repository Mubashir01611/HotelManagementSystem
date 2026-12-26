// How guests reach the hotel. Guests cannot change or cancel bookings themselves; they ask the hotel here.
// Change this one value to update the address everywhere on the site.
export const HOTEL_CONTACT_EMAIL = 'mubashirazmaray@gmail.com';

/** A mailto link with an optional subject line, e.g. for a booking change request. */
export function hotelMailto(subject?: string): string {
  return 'mailto:' + HOTEL_CONTACT_EMAIL + (subject ? '?subject=' + encodeURIComponent(subject) : '');
}
