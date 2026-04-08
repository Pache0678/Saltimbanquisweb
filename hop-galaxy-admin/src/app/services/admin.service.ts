import { environment } from '../../environments/environment';
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Tarifa, Center, Faq } from '../models';

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private http = inject(HttpClient);
  private apiUrl = environment.apiUrl;

  // Tarifas
  getTarifas() { return this.http.get<Tarifa[]>(`${this.apiUrl}/tarifas`); }
  createTarifa(tarifa: Tarifa) { return this.http.post(`${this.apiUrl}/admin/tarifas`, tarifa); }
  updateTarifa(id: string, tarifa: Tarifa) { return this.http.put(`${this.apiUrl}/admin/tarifas/${id}`, tarifa); }
  deleteTarifa(id: string) { return this.http.delete(`${this.apiUrl}/admin/tarifas/${id}`); }

  // Centers
  getCenters() { return this.http.get<Center[]>(`${this.apiUrl}/centers`); }
  createCenter(center: Center) { return this.http.post(`${this.apiUrl}/admin/centers`, center); }
  updateCenter(id: string, center: Center) { return this.http.put(`${this.apiUrl}/admin/centers/${id}`, center); }
  deleteCenter(id: string) { return this.http.delete(`${this.apiUrl}/admin/centers/${id}`); }

  // FAQs
  getFaqs() { return this.http.get<Faq[]>(`${this.apiUrl}/faqs`); }
  createFaq(faq: Faq) { return this.http.post(`${this.apiUrl}/admin/faqs`, faq); }
  updateFaq(id: string, faq: Faq) { return this.http.put(`${this.apiUrl}/admin/faqs/${id}`, faq); }
  deleteFaq(id: string) { return this.http.delete(`${this.apiUrl}/admin/faqs/${id}`); }
}
