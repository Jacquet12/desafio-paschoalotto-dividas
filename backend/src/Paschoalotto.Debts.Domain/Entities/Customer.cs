using Paschoalotto.Debts.Domain.ValueObjects;

namespace Paschoalotto.Debts.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Cpf Cpf { get; private set; } = null!;
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public IReadOnlyCollection<Debt> Debts => _debts.AsReadOnly();

    private readonly List<Debt> _debts = [];

    private Customer()
    {
    }

    public Customer(Guid id, string name, Cpf cpf, string? email, string? phone, IEnumerable<Debt>? debts = null)
    {
        Id = id;
        Name = name;
        Cpf = cpf;
        Email = email;
        Phone = phone;

        if (debts is not null)
            _debts.AddRange(debts);
    }

    public void AddDebt(Debt debt) => _debts.Add(debt);
}
