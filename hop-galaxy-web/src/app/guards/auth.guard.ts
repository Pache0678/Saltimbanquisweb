import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { ApiService } from '../services/api.service';

export const authGuard = () => {
  const apiService = inject(ApiService);
  const router = inject(Router);

  if (apiService.getCurrentUserEmail()) {
    return true;
  }

  // Redirect to login if not authenticated
  router.navigate(['/login']);
  return false;
};
