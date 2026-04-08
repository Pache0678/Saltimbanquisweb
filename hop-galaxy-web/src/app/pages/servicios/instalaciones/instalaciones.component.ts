import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule, Location } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { BookingStateService } from '../../../services/booking-state.service';
import { ApiService } from '../../../services/api.service';

@Component({
  selector: 'app-instalaciones',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './instalaciones.component.html',
  styleUrl: './instalaciones.component.css'
})
export class InstalacionesComponent implements OnInit {
  private api = inject(ApiService);
  private location = inject(Location);
  private router = inject(Router);
  private bookingStateService = inject(BookingStateService);

  tarifas = signal<any[]>([]);
  loading = signal(true);

  ngOnInit() {
    this.api.getTarifasByCategory('juego').subscribe({
      next: (data) => {
        this.tarifas.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error loading facilities/juego tarifas', err);
        this.loading.set(false);
      }
    });
  }

  selectService(pack: string = 'individual') {
    this.bookingStateService.setPreselection('juego', pack);
    this.router.navigate(['/reserva']);
  }

  goBack() {
    this.location.back();
  }
}
