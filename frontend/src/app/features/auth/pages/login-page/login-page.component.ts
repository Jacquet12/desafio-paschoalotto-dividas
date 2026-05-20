import { NgIf } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';
import { AlertComponent } from '../../../../shared/components/alert/alert.component';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [NgIf, FormsModule, AlertComponent],
  templateUrl: './login-page.component.html',
  styleUrl: './login-page.component.scss'
})
export class LoginPageComponent {
  username = 'admin';
  password = 'admin123';
  loading = false;
  errorMessage = '';

  constructor(
    private readonly authService: AuthService,
    private readonly router: Router
  ) {}

  submit(): void {
    if (!this.username.trim() || !this.password.trim()) {
      this.errorMessage = 'Informe usuário e senha.';
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    this.authService.login(this.username.trim(), this.password).subscribe({
      next: () => {
        this.loading = false;
        this.router.navigate(['/debts']);
      },
      error: () => {
        this.loading = false;
        this.errorMessage = 'Credenciais inválidas. Verifique usuário e senha.';
      }
    });
  }
}
