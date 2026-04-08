import { environment } from '../../environments/environment';
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Tarifa, Center, Faq } from '../models';

@Injectable({
  providedIn: 'root'
})
export class ContentService {
  private http = inject(HttpClient);
  private apiUrl = environment.apiUrl;

  getTarifas(): Observable<Tarifa[]> {
    return this.http.get<Tarifa[]>(`${this.apiUrl}/tarifas`);
  }

  getTarifasByCategory(category: string): Observable<Tarifa[]> {
    return this.http.get<Tarifa[]>(`${this.apiUrl}/tarifas/${category}`);
  }

  getCenters(): Observable<Center[]> {
    return this.http.get<Center[]>(`${this.apiUrl}/centers`);
  }

  getCenterBySlug(slug: string): Observable<Center> {
    return this.http.get<Center>(`${this.apiUrl}/centers/${slug}`);
  }

  getAvailability(slug: string, date: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/availability/${slug}/${date}`);
  }

  getFaqs(): Observable<Faq[]> {
    return this.http.get<Faq[]>(`${this.apiUrl}/faqs`);
  }

  sendContactForm(data: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/contact`, data);
  }
}
