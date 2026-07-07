import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  // Never add token to auth endpoints
  const isAuthEndpoint = req.url.includes('/api/auth/');

  // Safe token read — try localStorage first, fall back to sessionStorage
  // Wrapped in try/catch because Edge's Tracking Prevention can THROW on localStorage access
  let token: string | null = null;
  try {
    token = localStorage.getItem('authToken');
  } catch { /* localStorage blocked */ }

  if (!token) {
    try {
      token = sessionStorage.getItem('authToken');
    } catch { /* sessionStorage also blocked */ }
  }

  if (token && !isAuthEndpoint) {
    const cloned = req.clone({
      setHeaders: { Authorization: `Bearer ${token}` }
    });
    return next(cloned);
  }

  return next(req);
};
