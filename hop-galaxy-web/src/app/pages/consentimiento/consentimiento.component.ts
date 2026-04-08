import { Component, OnInit, ViewChild, ElementRef, AfterViewInit } from '@angular/core';
import { ToastService } from '../../services/toast.service';
import { Router } from '@angular/router';
import { ApiService } from '../../services/api.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-consentimiento',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './consentimiento.component.html',
  styles: ``
})
export class ConsentimientoComponent implements OnInit, AfterViewInit {
  @ViewChild('signatureCanvas') canvasRef!: ElementRef<HTMLCanvasElement>;
  private ctx!: CanvasRenderingContext2D;
  private isDrawing = false;
  
  consentData = {
    signerName: '',
    participants: '',
    accepted: false,
    signature: '' // Base64 of the signature
  };

  constructor(
    private toastService: ToastService, 
    private router: Router,
    private apiService: ApiService
  ) {}

  ngOnInit() {}

  ngAfterViewInit() {
    const canvas = this.canvasRef.nativeElement;
    
    // Set internal resolution to match display size (avoids scaling issues)
    const rect = canvas.getBoundingClientRect();
    canvas.width = rect.width;
    canvas.height = rect.height;

    this.ctx = canvas.getContext('2d')!;
    this.ctx.strokeStyle = '#000';
    this.ctx.lineWidth = 2;
    this.ctx.lineCap = 'round';
  }

  // Mouse logic
  startDrawing(event: MouseEvent) {
    this.isDrawing = true;
    this.draw(event);
  }

  draw(event: MouseEvent) {
    if (!this.isDrawing) return;
    const rect = this.canvasRef.nativeElement.getBoundingClientRect();
    const x = event.clientX - rect.left;
    const y = event.clientY - rect.top;

    this.ctx.lineTo(x, y);
    this.ctx.stroke();
    this.ctx.beginPath();
    this.ctx.moveTo(x, y);
  }

  // Touch logic
  startDrawingTouch(event: TouchEvent) {
    event.preventDefault();
    this.isDrawing = true;
    this.drawTouch(event);
  }

  drawTouch(event: TouchEvent) {
    if (!this.isDrawing) return;
    event.preventDefault();
    const rect = this.canvasRef.nativeElement.getBoundingClientRect();
    const touch = event.touches[0];
    const x = touch.clientX - rect.left;
    const y = touch.clientY - rect.top;

    this.ctx.lineTo(x, y);
    this.ctx.stroke();
    this.ctx.beginPath();
    this.ctx.moveTo(x, y);
  }

  stopDrawing() {
    this.isDrawing = false;
    this.ctx.beginPath();
  }

  clearSignature() {
    const canvas = this.canvasRef.nativeElement;
    this.ctx.clearRect(0, 0, canvas.width, canvas.height);
  }

  onSubmit() {
    // Save signature as base64
    this.consentData.signature = this.canvasRef.nativeElement.toDataURL();

    if (!this.consentData.signerName || !this.consentData.participants || !this.consentData.accepted) {
      this.toastService.show('Por favor, completa todos los campos y firma el documento.', 'error');
      return;
    }

    this.apiService.saveConsent(this.consentData).subscribe({
      next: () => {
        this.toastService.show('¡Consentimiento guardado! Procede al pago.', 'success');
        setTimeout(() => {
            this.router.navigate(['/compra']);
        }, 1500);
      },
      error: (err) => {
        console.error('Error saving consent', err);
        this.toastService.show('Error al guardar el consentimiento.', 'error');
      }
    });
  }
}
