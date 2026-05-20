namespace Paschoalotto.Debts.Application.DTOs;

public class CustomerDebtsResponse
{
    public string CustomerName { get; init; } = string.Empty;
    public string Cpf { get; init; } = string.Empty;
    public IReadOnlyList<DebtSummaryResponse> Debts { get; init; } = [];
}
