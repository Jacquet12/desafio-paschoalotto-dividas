import { CurrencyPipe, DatePipe, NgFor, NgIf } from '@angular/common';
import { Component, Input } from '@angular/core';
import { DebtDetail } from '../../models/debt.models';

@Component({
  selector: 'app-debt-details',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, NgFor, NgIf],
  templateUrl: './debt-details.component.html',
  styleUrl: './debt-details.component.scss'
})
export class DebtDetailsComponent {
  @Input() productName = '';
  @Input() items: DebtDetail[] = [];
}
