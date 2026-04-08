import { Injectable, inject } from '@angular/core';
import { AdminService } from './admin.service';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private admin = inject(AdminService);

  getTarifas() { return this.admin.getTarifas(); }
  createTarifa(tarifa: any) { return this.admin.createTarifa(tarifa); }
  updateTarifa(id: string, tarifa: any) { return this.admin.updateTarifa(id, tarifa); }
  deleteTarifa(id: string) { return this.admin.deleteTarifa(id); }

  getCenters() { return this.admin.getCenters(); }
  createCenter(center: any) { return this.admin.createCenter(center); }
  updateCenter(id: string, center: any) { return this.admin.updateCenter(id, center); }
  deleteCenter(id: string) { return this.admin.deleteCenter(id); }

  getFaqs() { return this.admin.getFaqs(); }
  createFaq(faq: any) { return this.admin.createFaq(faq); }
  updateFaq(id: string, faq: any) { return this.admin.updateFaq(id, faq); }
  deleteFaq(id: string) { return this.admin.deleteFaq(id); }
}
