import { CurrencyPipe, NgFor, NgIf } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';
import { AlertComponent } from '../../../../shared/components/alert/alert.component';
import { HeaderComponent } from '../../../../shared/components/header/header.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import {
  digitsOnly,
  formatCpf,
  formatCpfInput,
  sumTotals
} from '../../../../shared/utils/format.utils';
import { DebtCardComponent } from '../../components/debt-card/debt-card.component';
import { DebtDetailsComponent } from '../../components/debt-details/debt-details.component';
import { CustomerDebts, DebtSummary } from '../../models/debt.models';
import { DebtService } from '../../services/debt.service';

@Component({
  selector: 'app-debt-search-page',
  standalone: true,
  imports: [
    NgFor,
    NgIf,
    CurrencyPipe,
    FormsModule,
    HeaderComponent,
    LoadingComponent,
    AlertComponent,
    DebtCardComponent,
    DebtDetailsComponent
  ],
  templateUrl: './debt-search-page.component.html',
  styleUrl: './debt-search-page.component.scss'
})
export class DebtSearchPageComponent {
  cpf = '';
  loading = false;
  errorMessage = '';
  infoMessage = '';
  result: CustomerDebts | null = null;
  selected: DebtSummary | null = null;
  searched = false;

  constructor(
    private readonly debtService: DebtService,
    private readonly authService: AuthService,
    private readonly router: Router
  ) {}

  onCpfInput(value: string): void {
    this.cpf = formatCpfInput(value);
  }

  get formattedCpf(): string {
    return this.result ? formatCpf(this.result.cpf) : '';
  }

  get productCount(): number {
    return this.result?.debts.length ?? 0;
  }

  get grandTotal(): number {
    if (!this.result?.debts.length) {
      return 0;
    }
    return sumTotals(this.result.debts.map((debt) => debt.totalUpdatedAmount));
  }

  search(): void {
    const normalizedCpf = digitsOnly(this.cpf);
    if (!normalizedCpf) {
      this.errorMessage = 'Informe um CPF válido.';
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.infoMessage = '';
    this.result = null;
    this.selected = null;
    this.searched = true;

    this.debtService.getByCpf(normalizedCpf).subscribe({
      next: (response) => {
        this.loading = false;
        if (!response.success) {
          this.errorMessage = response.message || 'Não foi possível consultar as dívidas.';
          return;
        }

        if (!response.data?.debts?.length) {
          this.infoMessage = response.message || 'Nenhuma dívida encontrada para o CPF informado.';
          this.result = response.data ?? null;
          return;
        }

        this.result = response.data;
        this.infoMessage = response.message;
      },
      error: (error: HttpErrorResponse) => {
        this.loading = false;
        const body = error.error as { message?: string; success?: boolean } | null;
        if (error.status === 400 && body?.message) {
          this.errorMessage = body.message;
          return;
        }
        this.errorMessage = 'Não foi possível consultar as dívidas. Tente novamente.';
      }
    });
  }

  showDetails(summary: DebtSummary): void {
    this.selected = this.selected?.productName === summary.productName ? null : summary;
  }

  isSelected(summary: DebtSummary): boolean {
    return this.selected?.productName === summary.productName;
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
