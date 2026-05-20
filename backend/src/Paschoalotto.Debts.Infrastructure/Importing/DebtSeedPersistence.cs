using Microsoft.EntityFrameworkCore;
using Paschoalotto.Debts.Application.Importing;
using Paschoalotto.Debts.Infrastructure.Importing.Models;
using Paschoalotto.Debts.Infrastructure.Persistence;
using Paschoalotto.Debts.Infrastructure.Persistence.Entities;

namespace Paschoalotto.Debts.Infrastructure.Importing;

public class DebtSeedPersistence
{
    private readonly AppDbContext _context;

    public DebtSeedPersistence(AppDbContext context) => _context = context;

    public async Task<SeedImportResult> PersistRowsAsync(
        IEnumerable<ParsedDebtRow> rows,
        string source,
        CancellationToken cancellationToken = default)
    {
        var customersByCpf = await _context.Customers
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Cpf, cancellationToken);

        var existingDebts = await _context.Debts
            .AsNoTracking()
            .Select(d => new { d.CustomerId, d.ProductName, d.InstallmentNumber })
            .ToListAsync(cancellationToken);

        var debtKeys = existingDebts
            .Select(d => $"{d.CustomerId}|{d.ProductName}|{d.InstallmentNumber}")
            .ToHashSet(StringComparer.Ordinal);

        var newCustomers = new Dictionary<string, CustomerEntity>(StringComparer.Ordinal);
        var customersImported = 0;
        var debtsImported = 0;
        var skippedRows = 0;

        foreach (var parsed in rows)
        {
            if (!customersByCpf.TryGetValue(parsed.Cpf, out var customer))
            {
                if (!newCustomers.TryGetValue(parsed.Cpf, out customer))
                {
                    customer = new CustomerEntity
                    {
                        Id = Guid.NewGuid(),
                        Name = parsed.Name,
                        Cpf = parsed.Cpf,
                        Email = parsed.Email,
                        Phone = parsed.Phone,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Customers.Add(customer);
                    newCustomers[parsed.Cpf] = customer;
                    customersByCpf[parsed.Cpf] = customer;
                    customersImported++;
                }
            }

            var debtKey = $"{customer.Id}|{parsed.ProductName}|{parsed.InstallmentNumber}";
            if (debtKeys.Contains(debtKey))
            {
                skippedRows++;
                continue;
            }

            _context.Debts.Add(new DebtEntity
            {
                Id = Guid.NewGuid(),
                CustomerId = customer.Id,
                ProductName = parsed.ProductName,
                InstallmentNumber = parsed.InstallmentNumber,
                OriginalAmount = parsed.OriginalAmount,
                DueDate = parsed.DueDate,
                AdministrativeFee = parsed.AdministrativeFee,
                CreatedAt = DateTime.UtcNow
            });

            debtKeys.Add(debtKey);
            debtsImported++;
        }

        if (customersImported > 0 || debtsImported > 0)
            await _context.SaveChangesAsync(cancellationToken);

        return new SeedImportResult(customersImported, debtsImported, skippedRows, source);
    }
}
