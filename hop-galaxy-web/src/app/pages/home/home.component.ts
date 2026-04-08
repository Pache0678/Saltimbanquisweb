import { Component, AfterViewInit, ViewChild, ElementRef, inject, OnInit, signal } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ToastService } from '../../services/toast.service';
import { ApiService } from '../../services/api.service';
import { Title, Meta } from '@angular/platform-browser';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterModule, CommonModule],
  templateUrl: './home.component.html',
  styles: ``
})
export class HomeComponent implements OnInit, AfterViewInit {
  @ViewChild('heroVideo') heroVideo!: ElementRef<HTMLVideoElement>;

  private toastService = inject(ToastService);
  private api = inject(ApiService);
  private title = inject(Title);
  private meta = inject(Meta);
  
  centers = signal<any[]>([]);

  ngOnInit() {
    this.title.setTitle('Saltimbanquis club | Trampoline Park Madrid y Boadilla');
    this.meta.updateTag({ name: 'description', content: 'El Trampoline Park donde puede disfrutar toda la familia en Madrid y Boadilla. Salta, juega y vive una experiencia única.' });
    this.meta.updateTag({ property: 'og:title', content: 'Saltimbanquis club - Diversión sin límites' });

    this.api.getCenters().subscribe({
      next: (data) => this.centers.set(data),
      error: (err) => console.error('Error loading centers', err)
    });
  }

  ngAfterViewInit() {
    if (this.heroVideo) {
      const video = this.heroVideo.nativeElement;
      video.muted = true;
      video.defaultMuted = true;
      video.load();
      setTimeout(() => {
        video.play().catch(error => {
          console.warn("Autoplay was prevented on first try, retrying...", error);
          video.play().catch(e => console.error("Final autoplay error:", e));
        });
      }, 50);
    }
  }

  onReservaClick() {
    this.toastService.show('Redirigiendo al sistema de reservas...');
  }
}

