using Paschoalotto.Debts.Domain.Constants;
using Paschoalotto.Debts.Domain.Entities;
using Paschoalotto.Debts.Domain.ValueObjects;

namespace Paschoalotto.Debts.Domain.Services;

public record DebtCalculationResult(
    int DaysOverdue,
    decimal FineAmount,
    decimal InterestAmount,
    decimal UpdatedAmount);

public class DebtCalculationService
{
    public DebtCalculationResult Calculate(Debt debt, DateOnly referenceDate)
    {
        var daysOverdue = CalculateDaysOverdue(debt.DueDate, referenceDate);
        var fineAmount = Money.Round(debt.OriginalAmount * DebtCalculationConstants.FineRate);
        var interestAmount = daysOverdue == 0
            ? 0m
            : Money.Round(
                debt.OriginalAmount
                * DebtCalculationConstants.MonthlyInterestRate
                / DebtCalculationConstants.DaysInMonth
                * daysOverdue);

        var updatedAmount = Money.Round(
            debt.OriginalAmount + fineAmount + interestAmount + debt.AdministrativeFee);

        return new DebtCalculationResult(daysOverdue, fineAmount, interestAmount, updatedAmount);
    }

    public decimal SumUpdatedAmounts(IEnumerable<decimal> updatedAmounts) =>
        Money.Round(updatedAmounts.Sum());

    public static int CalculateDaysOverdue(DateOnly dueDate, DateOnly referenceDate)
    {
        var days = referenceDate.DayNumber - dueDate.DayNumber;
        return days > 0 ? days : 0;
    }
}
