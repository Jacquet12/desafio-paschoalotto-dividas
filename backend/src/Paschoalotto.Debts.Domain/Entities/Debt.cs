namespace Paschoalotto.Debts.Domain.Entities;

public class Debt
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public int InstallmentNumber { get; private set; }
    public decimal OriginalAmount { get; private set; }
    public DateOnly DueDate { get; private set; }
    public decimal AdministrativeFee { get; private set; }

    private Debt()
    {
    }

    public Debt(
        Guid id,
        Guid customerId,
        string productName,
        int installmentNumber,
        decimal originalAmount,
        DateOnly dueDate,
        decimal administrativeFee)
    {
        Id = id;
        CustomerId = customerId;
        ProductName = productName;
        InstallmentNumber = installmentNumber;
        OriginalAmount = originalAmount;
        DueDate = dueDate;
        AdministrativeFee = administrativeFee;
    }
}
