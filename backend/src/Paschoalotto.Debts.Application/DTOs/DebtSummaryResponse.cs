namespace Paschoalotto.Debts.Application.DTOs;

public class DebtSummaryResponse
{
    public string ProductName { get; init; } = string.Empty;
    public decimal TotalUpdatedAmount { get; init; }
    public IReadOnlyList<DebtDetailResponse> Items { get; init; } = [];
}
