using Microsoft.EntityFrameworkCore;
using Paschoalotto.Debts.Application.Interfaces;
using Paschoalotto.Debts.Domain.Entities;
using Paschoalotto.Debts.Domain.ValueObjects;

namespace Paschoalotto.Debts.Infrastructure.Persistence.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;

    public CustomerRepository(AppDbContext context) => _context = context;

    public async Task<Customer?> GetByCpfWithDebtsAsync(string cpf, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Customers
            .AsNoTracking()
            .Include(c => c.Debts)
            .FirstOrDefaultAsync(c => c.Cpf == cpf, cancellationToken);

        if (entity is null)
            return null;

        var debts = entity.Debts.Select(d => new Debt(
            d.Id,
            d.CustomerId,
            d.ProductName,
            d.InstallmentNumber,
            d.OriginalAmount,
            d.DueDate,
            d.AdministrativeFee));

        return new Customer(
            entity.Id,
            entity.Name,
            Cpf.Create(entity.Cpf),
            entity.Email,
            entity.Phone,
            debts);
    }
}
