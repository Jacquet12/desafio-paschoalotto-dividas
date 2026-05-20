namespace Paschoalotto.Debts.Infrastructure.Persistence.Entities;

public class CustomerEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<DebtEntity> Debts { get; set; } = [];
}
