import { environment } from '../../environments/environment';
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class BookingService {
  private http = inject(HttpClient);
  private auth = inject(AuthService);
  private apiUrl = `${environment.apiUrl}/bookings`;
  private currentBooking: any = null;

  createBooking(bookingData: any): Observable<any> {
    const email = this.auth.getCurrentUserEmail();
    return this.http.post(`${this.apiUrl}`, { email, ...bookingData });
  }

  getUserBookings(email: string): Observable<any> {
    return this.http.get(`${this.apiUrl}/${email}`);
  }

  archiveBooking(id: string): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}/archive`, {});
  }

  deleteBooking(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  saveConsent(consentData: any): Observable<any> {
    const email = this.auth.getCurrentUserEmail();
    return this.http.post(`${environment.apiUrl}/consent`, {
      email,
      ...consentData
    });
  }

  getUserConsents(email: string): Observable<any[]> {
    return this.http.get<any[]>(`${environment.apiUrl}/consent/${email}`);
  }

  setPendingBooking(booking: any) {
    this.currentBooking = booking;
  }

  getPendingBooking() {
    return this.currentBooking;
  }
}
