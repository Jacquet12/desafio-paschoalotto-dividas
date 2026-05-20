import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class TokenStorageService {
  private readonly key = 'paschoalotto_access_token';

  getToken(): string | null {
    return sessionStorage.getItem(this.key);
  }

  hasToken(): boolean {
    return !!this.getToken();
  }

  setToken(token: string): void {
    sessionStorage.setItem(this.key, token);
  }

  clear(): void {
    sessionStorage.removeItem(this.key);
  }
}
