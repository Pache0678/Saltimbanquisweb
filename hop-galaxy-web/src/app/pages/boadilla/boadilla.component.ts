import { Component, inject, OnInit, signal } from '@angular/core';
import { ToastService } from '../../services/toast.service';
import { ApiService } from '../../services/api.service';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-boadilla',
  standalone: true,
  imports: [RouterModule, CommonModule],
  templateUrl: './boadilla.component.html',
  styles: ``
})
export class BoadillaComponent implements OnInit {
  private toastService = inject(ToastService);
  private api = inject(ApiService);

  center = signal<any>(null);
  loading = signal(true);

  ngOnInit() {
    this.api.getCenterBySlug('boadilla').subscribe({
      next: (data) => {
        this.center.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error loading boadilla center', err);
        this.loading.set(false);
      }
    });
  }

  onConsult(msg: string) {
    this.toastService.show(msg);
  }
}
