import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from '../../../core/models/api-response.model';
import { digitsOnly } from '../../../shared/utils/format.utils';
import { environment } from '../../../../environments/environment';
import { CustomerDebts } from '../models/debt.models';

@Injectable({ providedIn: 'root' })
export class DebtService {
  constructor(private readonly http: HttpClient) {}

  getByCpf(cpf: string): Observable<ApiResponse<CustomerDebts>> {
    return this.http.get<ApiResponse<CustomerDebts>>(
      `${environment.apiUrl}/api/v1/debts/${digitsOnly(cpf)}`
    );
  }
}
