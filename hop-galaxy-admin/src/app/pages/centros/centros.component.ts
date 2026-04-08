import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { Center } from '../../models';

@Component({
  selector: 'app-centros',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './centros.component.html',
  styleUrls: ['./centros.component.css']
})
export class CentrosComponent implements OnInit {
  private api = inject(ApiService);
  
  centros = signal<Center[]>([]);
  loading = signal<boolean>(true);
  error = signal<string | null>(null);
  
  editingCentro = signal<Center | null>(null);

  ngOnInit() {
    this.loadCentros();
  }

  loadCentros() {
    this.loading.set(true);
    this.api.getCenters().subscribe({
      next: (data) => {
        this.centros.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error loading centers', err);
        this.error.set('Failed to load centers data.');
        this.loading.set(false);
      }
    });
  }

  addNew() {
    this.editingCentro.set({
      name: '',
      slug: '',
      address: '',
      phone: '',
      email: '',
      schedules: [{ day: 'Lunes - Jueves', hours: '16:00 - 21:00' }]
    });
  }

  edit(centro: Center) {
    this.editingCentro.set(JSON.parse(JSON.stringify(centro))); // Deep clone
  }

  cancel() {
    this.editingCentro.set(null);
  }

  addSchedule() {
    const current = this.editingCentro();
    if (current) {
      current.schedules.push({ day: '', hours: '' });
    }
  }

  removeSchedule(index: number) {
    const current = this.editingCentro();
    if (current) {
      current.schedules.splice(index, 1);
    }
  }

  save() {
    const current = this.editingCentro();
    if (!current) return;

    this.loading.set(true);
    
    const obs = current.id 
      ? this.api.updateCenter(current.id, current)
      : this.api.createCenter(current);

    obs.subscribe({
      next: () => {
        this.loadCentros();
        this.editingCentro.set(null);
      },
      error: (err) => {
        console.error('Error saving center', err);
        this.error.set('Failed to save center data.');
        this.loading.set(false);
      }
    });
  }

  delete(centro: Center) {
    if (!centro.id) return;
    if (!confirm(`¿Estás seguro de que quieres eliminar el centro "${centro.name}"?`)) return;

    this.loading.set(true);
    this.api.deleteCenter(centro.id).subscribe({
      next: () => {
        this.loadCentros();
      },
      error: (err) => {
        console.error('Error deleting center', err);
        this.error.set('Failed to delete center.');
        this.loading.set(false);
      }
    });
  }
}
