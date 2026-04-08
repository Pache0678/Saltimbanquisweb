import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { Faq } from '../../models';

@Component({
  selector: 'app-faqs',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './faqs.component.html',
  styleUrls: ['./faqs.component.css']
})
export class FaqsComponent implements OnInit {
  private api = inject(ApiService);
  
  faqs = signal<Faq[]>([]);
  loading = signal<boolean>(true);
  error = signal<string | null>(null);
  
  editingFaq = signal<Faq | null>(null);

  ngOnInit() {
    this.loadFaqs();
  }

  loadFaqs() {
    this.loading.set(true);
    this.api.getFaqs().subscribe({
      next: (data) => {
        // Sort explicitly by order as safety measure
        data.sort((a, b) => a.order - b.order);
        this.faqs.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error loading FAQs', err);
        this.error.set('Error cargando las preguntas frecuentes.');
        this.loading.set(false);
      }
    });
  }

  editFaq(faq: Faq) {
    this.editingFaq.set({ ...faq }); // Clone for editing
  }

  addNewFaq() {
    // Generate next order number
    const nextOrder = this.faqs().length > 0 
      ? Math.max(...this.faqs().map(f => f.order)) + 1 
      : 1;

    this.editingFaq.set({
      question: '',
      answer: '',
      order: nextOrder
    });
  }

  cancelEdit() {
    this.editingFaq.set(null);
    this.error.set(null);
  }

  saveFaq() {
    const current = this.editingFaq();
    if (!current) return;

    this.loading.set(true);
    
    const request = current.id 
      ? this.api.updateFaq(current.id, current)
      : this.api.createFaq(current);

    request.subscribe({
      next: () => {
        this.loadFaqs(); // Reload to get fresh data
        this.editingFaq.set(null);
      },
      error: (err) => {
        console.error('Error saving FAQ', err);
        this.error.set('No se pudo guardar la pregunta frecuente.');
        this.loading.set(false);
      }
    });
  }

  deleteFaq(id: string) {
    if (!confirm('¿Estás seguro de que quieres eliminar esta pregunta?')) return;

    this.loading.set(true);
    this.api.deleteFaq(id).subscribe({
      next: () => {
        this.loadFaqs();
      },
      error: (err) => {
        console.error('Error deleting FAQ', err);
        this.error.set('No se pudo borrar la pregunta frecuente.');
        this.loading.set(false);
      }
    });
  }
}
