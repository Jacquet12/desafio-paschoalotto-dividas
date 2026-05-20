import { HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { tap } from 'rxjs';
import { environment } from '../../../environments/environment';

function maskCpfInUrl(url: string): string {
  const match = url.match(/\/api\/v1\/debts\/(\d{11})/);
  if (!match) {
    return url;
  }

  const cpf = match[1];
  return url.replace(cpf, `***.***.**-${cpf.slice(-2)}`);
}

export const httpLoggingInterceptor: HttpInterceptorFn = (req, next) => {
  if (environment.production) {
    return next(req);
  }

  const started = performance.now();
  const safeUrl = maskCpfInUrl(req.url);

  return next(req).pipe(
    tap({
      next: (event) => {
        if (event instanceof HttpResponse) {
          const elapsed = Math.round(performance.now() - started);
          console.info(`[HTTP] ${req.method} ${safeUrl} -> ${event.status} (${elapsed}ms)`);
        }
      },
      error: (error) => {
        const elapsed = Math.round(performance.now() - started);
        const status = error?.status ?? 'error';
        console.error(`[HTTP] ${req.method} ${safeUrl} -> ${status} (${elapsed}ms)`, error);
      }
    })
  );
};
