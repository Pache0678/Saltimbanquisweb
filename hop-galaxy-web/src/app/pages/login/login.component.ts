import { Component, NgZone, AfterViewInit } from '@angular/core';
import { ToastService } from '../../services/toast.service';
import { ApiService } from '../../services/api.service';
import { RouterModule, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

declare var google: any;

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [RouterModule, FormsModule, CommonModule],
  templateUrl: './login.component.html',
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
export class LoginComponent implements AfterViewInit {
  loginData = {
    email: '',
    password: ''
  };

  loading = false;

  constructor(
    private toastService: ToastService, 
    private apiService: ApiService,
    private router: Router,
    private ngZone: NgZone
  ) {}

  ngAfterViewInit() {
    // Inicializar Google Sign-In
    if (typeof google !== 'undefined') {
      google.accounts.id.initialize({
        client_id: '1059922185777-jpbc74dp86n0i1s3ec3hjm0effd589rn.apps.googleusercontent.com',
        callback: this.handleCredentialResponse.bind(this)
      });
      google.accounts.id.renderButton(
        document.getElementById("googleBtnContainer"),
        { theme: "outline", size: "large", width: "100%" }
      );
    }
  }

  handleCredentialResponse(response: any) {
    this.ngZone.run(() => {
      this.onGoogleLogin(response.credential);
    });
  }

  onGoogleLogin(idToken: string) {
    this.loading = true;
    this.toastService.show('Iniciando sesión con Google...', 'info');

    this.apiService.googleLogin(idToken).subscribe({
      next: (response: any) => {
        this.loading = false;
        if (!response.error) {
          this.toastService.show('¡Bienvenido! 🚀', 'success');
          this.router.navigate(['/area-cliente']);
        } else {
          this.toastService.show('Error Google: ' + (response.message || 'Error desconocido'), 'error');
        }
      },
      error: (err) => {
        this.loading = false;
        console.error('Google login error', err);
        this.toastService.show('Error de conexión con el servidor', 'error');
      }
    });
  }

  onLogin() {
    if (!this.loginData.email || !this.loginData.password) {
      this.toastService.show('Por favor, rellena todos los campos');
      return;
    }

    this.loading = true;
    this.toastService.show('Iniciando sesión...', 'info');

    this.apiService.login(this.loginData).subscribe({
      next: (response: any) => {
        this.loading = false;
        // Según lo que devuelva GSBase (asumimos success si no hay error)
        if (!response.error) {
          this.apiService.setCurrentUser(this.loginData.email);
          this.toastService.show('¡Bienvenido! 🚀', 'success');
          this.router.navigate(['/area-cliente']);
        } else {
          this.toastService.show('Error: ' + (response.message || 'Credenciales incorrectas'), 'error');
        }
      },
      error: (err) => {
        this.loading = false;
        console.error('Login error', err);
        this.toastService.show('Error de conexión con el servidor', 'error');
      }
    });
  }
}
