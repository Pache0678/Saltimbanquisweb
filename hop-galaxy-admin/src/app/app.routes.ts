import { Routes } from '@angular/router';
import { TarifasComponent } from './pages/tarifas/tarifas.component';
import { CentrosComponent } from './pages/centros/centros.component';
import { FaqsComponent } from './pages/faqs/faqs.component';

export const routes: Routes = [
  { path: 'tarifas', component: TarifasComponent },
  { path: 'centros', component: CentrosComponent },
  { path: 'faqs', component: FaqsComponent },
  { path: '', redirectTo: '/tarifas', pathMatch: 'full' }
];
