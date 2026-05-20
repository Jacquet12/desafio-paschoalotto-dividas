import { CurrencyPipe } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { maxValue } from '../../../../shared/utils/format.utils';
import { DebtSummary } from '../../models/debt.models';

@Component({
  selector: 'app-debt-card',
  standalone: true,
  imports: [CurrencyPipe],
  templateUrl: './debt-card.component.html',
  styleUrl: './debt-card.component.scss'
})
export class DebtCardComponent {
  @Input({ required: true }) debt!: DebtSummary;
  @Input() expanded = false;
  @Output() details = new EventEmitter<DebtSummary>();

  get installmentCount(): number {
    return this.debt.items.length;
  }

  get maxDaysOverdue(): number {
    return maxValue(this.debt.items.map((item) => item.daysOverdue));
  }

  onToggleDetails(): void {
    this.details.emit(this.debt);
  }
}
