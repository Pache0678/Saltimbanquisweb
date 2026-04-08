import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { ApiService } from '../../services/api.service';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-centro-detalle',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './centro-detalle.component.html',
  styles: ``
})
export class CentroDetalleComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private api = inject(ApiService);
  private toastService = inject(ToastService);

  center = signal<any>(null);
  loading = signal(true);
  slug = signal<string>('');

  ngOnInit() {
    this.route.params.subscribe(params => {
      const s = params['slug'];
      if (s) {
        this.slug.set(s);
        this.loadCenter(s);
      }
    });
  }

  loadCenter(slug: string) {
    this.loading.set(true);
    this.api.getCenterBySlug(slug).subscribe({
      next: (data) => {
        this.center.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error loading center', err);
        this.loading.set(false);
      }
    });
  }

  onConsult(msg: string) {
    this.toastService.show(msg);
  }
}
