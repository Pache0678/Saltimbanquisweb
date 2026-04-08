import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule, Location } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { BookingStateService } from '../../../services/booking-state.service';
import { ApiService } from '../../../services/api.service';

@Component({
  selector: 'app-fiesta-privada',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './fiesta-privada.component.html',
  styleUrl: './fiesta-privada.component.css'
})
export class FiestaPrivadaComponent implements OnInit {
  private api = inject(ApiService);
  private location = inject(Location);
  private router = inject(Router);
  private bookingStateService = inject(BookingStateService);

  privadaTarifa = signal<any>(null);
  loading = signal(true);

  ngOnInit() {
    this.api.getTarifasByCategory('excursion').subscribe({
      next: (data) => {
        const found = data.find(t => t.name.toLowerCase().includes('privado') || t.name.toLowerCase().includes('privada'));
        this.privadaTarifa.set(found);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error loading private party tarifa', err);
        this.loading.set(false);
      }
    });
  }

  selectService() {
    this.bookingStateService.setPreselection('juego', 'privada');
    this.router.navigate(['/reserva']);
  }

  goBack() {
    this.location.back();
  }
}
