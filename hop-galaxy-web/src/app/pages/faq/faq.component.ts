import { Component, OnInit, inject, signal } from '@angular/core';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-faq',
  standalone: true,
  imports: [],
  templateUrl: './faq.component.html',
  styles: ``
})
export class FaqComponent implements OnInit {
  private api = inject(ApiService);
  
  openIndex: number | null = null;
  faqs = signal<any[]>([]);
  loading = signal(true);

  ngOnInit() {
    this.api.getFaqs().subscribe({
      next: (data) => {
        this.faqs.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error loading FAQs', err);
        this.loading.set(false);
      }
    });
  }

  toggleFaq(index: number) {
    this.openIndex = this.openIndex === index ? null : index;
  }
}
