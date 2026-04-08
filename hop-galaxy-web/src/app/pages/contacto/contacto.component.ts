import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ToastService } from '../../services/toast.service';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-contacto',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './contacto.component.html',
  styles: ``
})
export class ContactoComponent implements OnInit {
  private api = inject(ApiService);
  private toastService = inject(ToastService);
  
  centers = signal<any[]>([]);
  loading = signal(false);

  form = {
    name: '',
    email: '',
    center: '',
    message: ''
  };

  ngOnInit() {
    this.api.getCenters().subscribe({
      next: (data) => {
        this.centers.set(data);
        if (data.length > 0) {
          this.form.center = data[0].name; // pre-select first center
        }
      },
      error: (err) => console.error('Error fetching centers', err)
    });
  }

  onSubmit() {
    if (!this.form.name || !this.form.email || !this.form.message) {
      this.toastService.show('Por favor, rellena todos los campos');
      return;
    }

    this.loading.set(true);
    this.api.sendContactForm(this.form).subscribe({
      next: () => {
        this.toastService.show('¡Mensaje enviado! Te responderemos pronto');
        this.form = { name: '', email: '', center: this.centers().length > 0 ? this.centers()[0].name : '', message: '' };
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error enviando contacto', err);
        this.toastService.show('Hubo un error al enviar el mensaje. Revisa las credenciales de email si estás en desarrollo.');
        this.loading.set(false);
      }
    });
  }
}
