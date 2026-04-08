import { Component, OnInit } from '@angular/core';
import { ToastService } from '../../services/toast.service';
import { Router } from '@angular/router';
import { ApiService } from '../../services/api.service';
import { CartService } from '../../services/cart.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-compra',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './compra.component.html',
  styles: ``
})
export class CompraComponent implements OnInit {
  
  booking: any = null;

  constructor(
    private toastService: ToastService, 
    private router: Router,
    private apiService: ApiService,
    private cartService: CartService
  ) {}

  ngOnInit() {
    this.booking = this.apiService.getPendingBooking();
    if (!this.booking) {
      this.toastService.show('No hay ninguna reserva pendiente', 'error');
      this.router.navigate(['/reserva']);
      return;
    }

    if (!this.apiService.getCurrentUserEmail()) {
      this.toastService.show('Debes iniciar sesión para finalizar la reserva', 'info');
      this.router.navigate(['/login']);
    }
  }

  onPay() {
    this.toastService.show('Procesando pago seguro...', 'info');
    
    // Simulamos el pago
    setTimeout(() => {
      this.apiService.createBooking(this.booking).subscribe({
        next: () => {
          this.toastService.show('¡Pago realizado con éxito! Reserva confirmada.', 'success');
          this.cartService.clear(); // Limpiamos el carrito tras el éxito
          this.router.navigate(['/area-cliente']);
        },
        error: (err) => {
          console.error('Error creating booking', err);
          const msg = err.error?.message || 'Error al confirmar la reserva. Inténtalo de nuevo.';
          this.toastService.show(msg, 'error');
        }
      });
    }, 1500);
  }
}
