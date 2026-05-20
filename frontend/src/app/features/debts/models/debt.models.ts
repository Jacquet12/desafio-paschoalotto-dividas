export interface DebtDetail {
  productName: string;
  installmentNumber: number;
  dueDate: string;
  originalAmount: number;
  fineAmount: number;
  interestAmount: number;
  administrativeFee: number;
  daysOverdue: number;
  updatedAmount: number;
}

export interface DebtSummary {
  productName: string;
  totalUpdatedAmount: number;
  items: DebtDetail[];
}

export interface CustomerDebts {
  customerName: string;
  cpf: string;
  debts: DebtSummary[];
}
