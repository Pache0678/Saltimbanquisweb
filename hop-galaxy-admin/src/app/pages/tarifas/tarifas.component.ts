import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { Tarifa } from '../../models';

@Component({
  selector: 'app-tarifas',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tarifas.component.html',
  styleUrls: ['./tarifas.component.css']
})
export class TarifasComponent implements OnInit {
  private api = inject(ApiService);
  
  tarifas = signal<Tarifa[]>([]);
  loading = signal<boolean>(true);
  error = signal<string | null>(null);
  
  editingTarifa = signal<Tarifa | null>(null);

  ngOnInit() {
    this.loadTarifas();
  }

  loadTarifas() {
    this.loading.set(true);
    this.api.getTarifas().subscribe({
      next: (data) => {
        this.tarifas.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error loading tarifas', err);
        this.error.set('Failed to load pricing data.');
        this.loading.set(false);
      }
    });
  }

  editTarifa(tarifa: Tarifa) {
    this.editingTarifa.set({ ...tarifa }); // Clone for editing
  }

  addNewTarifa() {
    this.editingTarifa.set({
      name: '',
      category: 'juego',
      price: 0,
      isFeatured: false,
      featuredTag: '',
      unit: '',
      who: '',
      note: '',
      image: '',
      isPack: false,
      minQuantity: 1,
      basePeopleCount: 0,
      extraPrice: 0
    });
  }

  cancelEdit() {
    this.editingTarifa.set(null);
    this.error.set(null);
  }

  saveTarifa() {
    const current = this.editingTarifa();
    if (!current) return;

    this.loading.set(true);
    
    const request = current.id 
      ? this.api.updateTarifa(current.id, current)
      : this.api.createTarifa(current);

    request.subscribe({
      next: () => {
        this.loadTarifas(); // Reload to get fresh data
        this.editingTarifa.set(null);
      },
      error: (err) => {
        console.error('Error saving tarifa', err);
        this.error.set('Failed to save pricing data.');
        this.loading.set(false);
      }
    });
  }

  deleteTarifa(id: string) {
    if (!confirm('¿Estás seguro de que quieres eliminar esta tarifa?')) return;

    this.loading.set(true);
    this.api.deleteTarifa(id).subscribe({
      next: () => {
        this.loadTarifas();
      },
      error: (err) => {
        console.error('Error deleting tarifa', err);
        this.error.set('Failed to delete tarifa.');
        this.loading.set(false);
      }
    });
  }

  getFullImageUrl(path: string | undefined): string {
    if (!path) return '';
    if (path.startsWith('http')) return path;
    // Assume it's a relative path from the web app (port 4200)
    return `http://localhost:4200/${path}`;
  }
}
