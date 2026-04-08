import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-tarifas',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './tarifas.component.html',
  styles: ``
})
export class TarifasComponent implements OnInit {
  private api = inject(ApiService);
  
  activeTab: 'juego' | 'cumple' | 'excursion' = 'juego';
  
  tarifasJuego = signal<any[]>([]);
  tarifasCumple = signal<any[]>([]);
  tarifasExcursion = signal<any[]>([]);
  loading = signal(true);

  private readonly imageMap: Record<string, string> = {
    'juego': {
      'bebé': 'assets/tarifa_bebe.png',
      'bebe': 'assets/tarifa_bebe.png',
      'infantil': 'assets/tarifa_infantil.png',
      'junior/adulto': 'assets/tarifa_junior.png',
      'familiar': 'assets/tarifa_familiar.png',
    } as any,
    'cumple': 'assets/servicio_cumpleanos.png',
    'excursion': 'assets/servicio_excursiones.png',
  };

  getTarifaImage(tarifa: any): string {
    if (tarifa.image) return tarifa.image;
    const cat = tarifa.category;
    if (cat === 'juego') {
      const key = (tarifa.name as string).toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g, '');
      const map = this.imageMap['juego'] as unknown as Record<string, string>;
      return map[key] || 'assets/tarifa_junior.png';
    }
    if (cat === 'cumple') return this.imageMap['cumple'];
    if (cat === 'excursion') return this.imageMap['excursion'];
    return 'assets/tarifa_junior.png';
  }

  ngOnInit() {
    this.api.getTarifas().subscribe({
      next: (data) => {
        this.tarifasJuego.set(data.filter(t => t.category === 'juego'));
        this.tarifasCumple.set(data.filter(t => t.category === 'cumple'));
        this.tarifasExcursion.set(data.filter(t => t.category === 'excursion'));
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error fetching tarifas:', err);
        this.loading.set(false);
      }
    });
  }

  setTab(tab: 'juego' | 'cumple' | 'excursion') {
    this.activeTab = tab;
  }
}
