namespace Paschoalotto.Debts.Infrastructure.Persistence.Entities;

public class DebtEntity
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int InstallmentNumber { get; set; }
    public decimal OriginalAmount { get; set; }
    public DateOnly DueDate { get; set; }
    public decimal AdministrativeFee { get; set; }
    public DateTime CreatedAt { get; set; }
    public CustomerEntity Customer { get; set; } = null!;
}
