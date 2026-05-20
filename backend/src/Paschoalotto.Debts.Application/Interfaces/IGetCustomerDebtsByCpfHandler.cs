using Paschoalotto.Debts.Application.UseCases.GetCustomerDebtsByCpf;

namespace Paschoalotto.Debts.Application.Interfaces;

public interface IGetCustomerDebtsByCpfHandler
{
    Task<GetCustomerDebtsByCpfResult> HandleAsync(
        GetCustomerDebtsByCpfQuery query,
        CancellationToken cancellationToken = default);
}
