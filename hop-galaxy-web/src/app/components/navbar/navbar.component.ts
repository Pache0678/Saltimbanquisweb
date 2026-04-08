import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { ToastService } from '../../services/toast.service';
import { ApiService } from '../../services/api.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './navbar.component.html',
  styles: ``
})
export class NavbarComponent {
  isMenuOpen = false;
  isLoggedIn = false;
  centers = signal<any[]>([]);
  private userSub: Subscription | null = null;

  constructor(
    private toastService: ToastService,
    private apiService: ApiService,
    private router: Router
  ) {}

  ngOnInit() {
    this.userSub = this.apiService.currentUser$.subscribe(email => {
      this.isLoggedIn = !!email;
    });

    this.loadCenters();
  }

  loadCenters() {
    this.apiService.getCenters().subscribe({
      next: (data) => this.centers.set(data),
      error: (err) => console.error('Error loading centers for navbar', err)
    });
  }

  ngOnDestroy() {
    if (this.userSub) this.userSub.unsubscribe();
  }

  toggleMenu() {
    this.isMenuOpen = !this.isMenuOpen;
  }

  closeMenu() {
    this.isMenuOpen = false;
  }

  onReservaClick() {
    this.closeMenu();
    this.toastService.show('¡Redirigiendo al sistema de reservas!');
  }

  onLogout() {
    this.closeMenu();
    this.apiService.logout();
    this.toastService.show('Sesión cerrada correctamente.');
    this.router.navigate(['/']);
  }
}
