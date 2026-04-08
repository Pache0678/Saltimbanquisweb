import { Component, inject, signal, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { ApiService } from '../../services/api.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [RouterModule, CommonModule],
  templateUrl: './footer.component.html',
  styles: ``
})
export class FooterComponent implements OnInit {
  private api = inject(ApiService);
  centers = signal<any[]>([]);

  ngOnInit() {
    this.api.getCenters().subscribe({
      next: (data) => this.centers.set(data),
      error: (err) => console.error('Error loading centers in footer', err)
    });
  }
}
