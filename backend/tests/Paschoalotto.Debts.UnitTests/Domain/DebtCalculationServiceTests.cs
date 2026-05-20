using FluentAssertions;
using Paschoalotto.Debts.Domain.Constants;
using Paschoalotto.Debts.Domain.Entities;
using Paschoalotto.Debts.Domain.Services;
using Paschoalotto.Debts.Domain.ValueObjects;

namespace Paschoalotto.Debts.UnitTests.Domain;

public class DebtCalculationServiceTests
{
    private readonly DebtCalculationService _sut = new();

    [Fact]
    public void Should_Calculate_Fixed_Fine_Of_2_Percent()
    {
        var debt = CreateDebt(originalAmount: 1000m, dueDate: new DateOnly(2025, 1, 1));
        var result = _sut.Calculate(debt, new DateOnly(2025, 2, 1));

        result.FineAmount.Should().Be(Money.Round(1000m * DebtCalculationConstants.FineRate));
    }

    [Fact]
    public void Should_Calculate_Interest_Proportional_To_Days_Overdue()
    {
        var debt = CreateDebt(originalAmount: 1000m, dueDate: new DateOnly(2025, 1, 1));
        var result = _sut.Calculate(debt, new DateOnly(2025, 1, 31));

        var expectedInterest = Money.Round(1000m * 0.03m / 30m * 30m);
        result.InterestAmount.Should().Be(expectedInterest);
    }

    [Fact]
    public void Should_Return_Zero_Days_Overdue_When_Debt_Not_Due()
    {
        var debt = CreateDebt(originalAmount: 500m, dueDate: new DateOnly(2026, 12, 31));
        var result = _sut.Calculate(debt, new DateOnly(2026, 1, 1));

        result.DaysOverdue.Should().Be(0);
        result.InterestAmount.Should().Be(0);
    }

    [Fact]
    public void Should_Calculate_Updated_Amount_Summing_All_Components()
    {
        var debt = CreateDebt(originalAmount: 1000m, dueDate: new DateOnly(2025, 1, 1), administrativeFee: 15m);
        var result = _sut.Calculate(debt, new DateOnly(2025, 1, 16));

        result.UpdatedAmount.Should().Be(
            Money.Round(debt.OriginalAmount + result.FineAmount + result.InterestAmount + debt.AdministrativeFee));
    }

    [Fact]
    public void Should_Round_Fine_Amount_To_Two_Decimal_Places()
    {
        var debt = CreateDebt(originalAmount: 403.64m, dueDate: new DateOnly(2025, 1, 1));
        var result = _sut.Calculate(debt, new DateOnly(2025, 2, 1));

        result.FineAmount.Should().Be(8.07m);
        DecimalPlaces(result.FineAmount).Should().BeLessThanOrEqualTo(2);
    }

    [Fact]
    public void Should_Round_Interest_Amount_To_Two_Decimal_Places()
    {
        var debt = CreateDebt(originalAmount: 403.64m, dueDate: new DateOnly(2025, 1, 1));
        var result = _sut.Calculate(debt, new DateOnly(2025, 2, 15));

        result.InterestAmount.Should().Be(18.16m);
        DecimalPlaces(result.InterestAmount).Should().BeLessThanOrEqualTo(2);
    }

    [Fact]
    public void Should_Round_Updated_Amount_To_Two_Decimal_Places()
    {
        var debt = CreateDebt(
            originalAmount: 403.64m,
            dueDate: new DateOnly(2025, 9, 21),
            administrativeFee: 41.56m);
        var result = _sut.Calculate(debt, new DateOnly(2025, 10, 21));

        result.UpdatedAmount.Should().Be(465.38m);
        DecimalPlaces(result.UpdatedAmount).Should().BeLessThanOrEqualTo(2);
    }

    [Fact]
    public void Should_Round_Total_Updated_Amount_To_Two_Decimal_Places()
    {
        var debt1 = CreateDebt(originalAmount: 403.64m, dueDate: new DateOnly(2025, 9, 21), administrativeFee: 41.56m);
        var debt2 = CreateDebt(originalAmount: 699.71m, dueDate: new DateOnly(2025, 10, 3), administrativeFee: 39.67m);
        var referenceDate = new DateOnly(2025, 11, 1);

        var updatedAmounts = new[]
        {
            _sut.Calculate(debt1, referenceDate).UpdatedAmount,
            _sut.Calculate(debt2, referenceDate).UpdatedAmount
        };

        var total = _sut.SumUpdatedAmounts(updatedAmounts);

        total.Should().Be(Money.Round(updatedAmounts.Sum()));
        DecimalPlaces(total).Should().BeLessThanOrEqualTo(2);
    }

    [Fact]
    public void Should_Round_Sum_Of_Updated_Amounts_Using_Away_From_Zero()
    {
        var total = _sut.SumUpdatedAmounts([10.335m, 20.335m]);

        total.Should().Be(30.67m);
    }

    [Fact]
    public void Should_Not_Round_Days_Overdue()
    {
        var debt = CreateDebt(originalAmount: 1000m, dueDate: new DateOnly(2025, 1, 1));
        var result = _sut.Calculate(debt, new DateOnly(2025, 3, 2));

        result.DaysOverdue.Should().Be(60);
    }

    private static int DecimalPlaces(decimal value)
    {
        var bits = decimal.GetBits(value);
        return (bits[3] >> 16) & 0x7F;
    }

    private static Debt CreateDebt(decimal originalAmount, DateOnly dueDate, decimal administrativeFee = 0m) =>
        new(Guid.NewGuid(), Guid.NewGuid(), "Produto Financeiro", 1, originalAmount, dueDate, administrativeFee);
}
