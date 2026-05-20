namespace Paschoalotto.Debts.Application.DTOs;

public class DebtDetailResponse
{
    public string ProductName { get; init; } = string.Empty;
    public int InstallmentNumber { get; init; }
    public DateOnly DueDate { get; init; }
    public decimal OriginalAmount { get; init; }
    public decimal FineAmount { get; init; }
    public decimal InterestAmount { get; init; }
    public decimal AdministrativeFee { get; init; }
    public int DaysOverdue { get; init; }
    public decimal UpdatedAmount { get; init; }
}
