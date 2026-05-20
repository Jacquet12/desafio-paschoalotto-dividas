using Paschoalotto.Debts.Application.DTOs;

namespace Paschoalotto.Debts.Application.UseCases.GetCustomerDebtsByCpf;

public record GetCustomerDebtsByCpfResult(
    ApiResponse<CustomerDebtsResponse> Response,
    bool IsInvalidCpf = false);
