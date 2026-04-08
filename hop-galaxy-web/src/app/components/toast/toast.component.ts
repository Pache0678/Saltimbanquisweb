import { Component, inject } from '@angular/core';
import { ToastService } from '../../services/toast.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-toast',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './toast.component.html',
  styles: `
    .toast-wrapper {
      position: fixed;
      bottom: 2rem;
      right: 2rem;
      z-index: 9999;
      pointer-events: none;
    }

    .toast-card {
      min-width: 300px;
      padding: 1rem 1.5rem;
      border-radius: 16px;
      display: flex;
      align-items: center;
      gap: 12px;
      box-shadow: 0 10px 40px rgba(0, 0, 0, 0.15);
      backdrop-filter: blur(12px) saturate(180%);
      -webkit-backdrop-filter: blur(12px);
      border: 1px solid rgba(255, 255, 255, 0.3);
      transform: translateY(100px);
      opacity: 0;
      transition: all 0.5s cubic-bezier(0.175, 0.885, 0.32, 1.275);
      pointer-events: auto;
    }

    .toast-card.visible {
      transform: translateY(0);
      opacity: 1;
    }

    .toast-card.success {
      background: rgba(46, 204, 113, 0.85);
      color: white;
    }

    .toast-card.error {
      background: rgba(231, 76, 60, 0.85);
      color: white;
    }

    .toast-card.info {
      background: rgba(92, 107, 192, 0.85);
      color: white;
    }

    .toast-icon {
      font-size: 1.5rem;
      display: flex;
      align-items: center;
      justify-content: center;
    }

    .toast-content {
      flex: 1;
      font-weight: 700;
      font-size: 1.1rem;
      font-family: 'Nunito', sans-serif;
      text-transform: uppercase;
      letter-spacing: 0.5px;
    }

    @keyframes shake {
      0%, 100% { transform: translateX(0); }
      25% { transform: translateX(-4px); }
      75% { transform: translateX(4px); }
    }

    .toast-card.error.visible {
      animation: shake 0.3s ease-in-out;
    }
  `
})
export class ToastComponent {
  toastService = inject(ToastService);
  message = this.toastService.message;
  visible = this.toastService.visible;
  type = this.toastService.type;
}
