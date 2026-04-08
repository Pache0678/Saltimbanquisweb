import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule, Location } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { BookingStateService } from '../../../services/booking-state.service';
import { ApiService } from '../../../services/api.service';

@Component({
  selector: 'app-cumpleanos',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './cumpleanos.component.html',
  styleUrl: './cumpleanos.component.css'
})
export class CumpleanosComponent implements OnInit {
  private api = inject(ApiService);
  private location = inject(Location);
  private router = inject(Router);
  private bookingStateService = inject(BookingStateService);

  tarifas = signal<any[]>([]);
  loading = signal(true);

  ngOnInit() {
    this.api.getTarifasByCategory('cumple').subscribe({
      next: (data) => {
        this.tarifas.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error loading cumple tarifas', err);
        this.loading.set(false);
      }
    });
  }

  selectPack(pack: string) {
    this.bookingStateService.setPreselection('cumple', pack);
    this.router.navigate(['/reserva']);
  }

  goBack() {
    this.location.back();
  }
}
