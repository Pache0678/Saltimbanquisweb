import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule, Location } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { BookingStateService } from '../../../services/booking-state.service';
import { ApiService } from '../../../services/api.service';

@Component({
  selector: 'app-excursiones',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './excursiones.component.html',
  styleUrl: './excursiones.component.css'
})
export class ExcursionesComponent implements OnInit {
  private api = inject(ApiService);
  private location = inject(Location);
  private router = inject(Router);
  private bookingStateService = inject(BookingStateService);

  tarifas = signal<any[]>([]);
  loading = signal(true);

  ngOnInit() {
    this.api.getTarifasByCategory('excursion').subscribe({
      next: (data) => {
        this.tarifas.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error loading excursion tarifas', err);
        this.loading.set(false);
      }
    });
  }

  selectPack(pack: string) {
    this.bookingStateService.setPreselection('excursion', pack);
    this.router.navigate(['/reserva']);
  }

  goBack() {
    this.location.back();
  }
}
