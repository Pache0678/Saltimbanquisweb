import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';
import { BookingService } from './booking.service';
import { ContentService } from './content.service';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private auth = inject(AuthService);
  private booking = inject(BookingService);
  private content = inject(ContentService);

  public currentUser$ = this.auth.currentUser$;

  // Auth methods delegated
  login(credentials: any) { return this.auth.login(credentials); }
  googleLogin(idToken: string) { return this.auth.googleLogin(idToken); }
  setCurrentUser(email: string) { this.auth.setCurrentUser(email); }
  getCurrentUserEmail() { return this.auth.getCurrentUserEmail(); }
  logout() { this.auth.logout(); }
  getUserProfile(email: string) { return this.auth.getUserProfile(email); }
  updateUserProfile(userData: any) { return this.auth.updateUserProfile(userData); }
  register(userData: any) { return this.auth.register(userData); }
  requestPasswordReset(email: string) { return this.auth.requestPasswordReset(email); }

  // Booking methods delegated
  createBooking(details: any) { return this.booking.createBooking(details); }
  getUserBookings(email: string) { return this.booking.getUserBookings(email); }
  archiveBooking(id: string) { return this.booking.archiveBooking(id); }
  deleteBooking(id: string) { return this.booking.deleteBooking(id); }
  saveConsent(consentData: any) { return this.booking.saveConsent(consentData); }
  getUserConsents(email: string) { return this.booking.getUserConsents(email); }
  setPendingBooking(booking: any) { this.booking.setPendingBooking(booking); }
  getPendingBooking() { return this.booking.getPendingBooking(); }

  // Content methods delegated
  getTarifas() { return this.content.getTarifas(); }
  getTarifasByCategory(category: string) { return this.content.getTarifasByCategory(category); }
  getCenters() { return this.content.getCenters(); }
  getCenterBySlug(slug: string) { return this.content.getCenterBySlug(slug); }
  getFaqs() { return this.content.getFaqs(); }
  sendContactForm(data: any) { return this.content.sendContactForm(data); }
}

