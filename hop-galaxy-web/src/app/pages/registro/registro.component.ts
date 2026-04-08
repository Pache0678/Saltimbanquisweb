import { Component } from '@angular/core';
import { ToastService } from '../../services/toast.service';
import { ApiService } from '../../services/api.service';
import { RouterModule, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-registro',
  standalone: true,
  imports: [RouterModule, FormsModule, CommonModule],
  templateUrl: './registro.component.html',
  styles: `
    :host {
        min-height: 100vh;
        display: flex;
        align-items: center;
        justify-content: center;
        padding: 6rem 2rem 3rem;
    }
  `
})
export class RegistroComponent {
  registerData = {
    nombre: '',
    apellidos: '',
    email: '',
    telefono: '',
    fechaNacimiento: '',
    password: '',
    centroFavorito: 'Barajas'
  };

  loading = false;
  
  constructor(
    private toastService: ToastService, 
    private apiService: ApiService,
    private router: Router
  ) {}

  onRegister() {
    if (!this.registerData.email || !this.registerData.password || !this.registerData.nombre) {
      this.toastService.show('Por favor, rellena los campos obligatorios', 'error');
      return;
    }

    this.loading = true;
    this.toastService.show('Creando cuenta...', 'info');

    this.apiService.register(this.registerData).subscribe({
      next: (response: any) => {
        this.loading = false;
        if (!response.error) {
          this.apiService.setCurrentUser(this.registerData.email);
          this.toastService.show('¡Cuenta creada! Bienvenido 🚀', 'success');
          this.router.navigate(['/area-cliente']);
        } else {
          this.toastService.show('Error: ' + (response.message || 'No se pudo crear la cuenta'), 'error');
        }
      },
      error: (err) => {
        this.loading = false;
        console.error('Registration error', err);
        this.toastService.show('Error de conexión con el servidor', 'error');
      }
    });
  }
}

