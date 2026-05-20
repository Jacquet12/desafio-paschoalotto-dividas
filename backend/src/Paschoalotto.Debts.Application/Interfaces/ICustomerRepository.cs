using Paschoalotto.Debts.Domain.Entities;

namespace Paschoalotto.Debts.Application.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByCpfWithDebtsAsync(string cpf, CancellationToken cancellationToken = default);
}
