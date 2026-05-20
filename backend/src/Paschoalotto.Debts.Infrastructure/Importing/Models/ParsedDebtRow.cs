namespace Paschoalotto.Debts.Infrastructure.Importing.Models;

public record ParsedDebtRow(
    string Name,
    string Cpf,
    string? Email,
    string? Phone,
    int InstallmentNumber,
    decimal OriginalAmount,
    DateOnly DueDate,
    decimal AdministrativeFee,
    string ProductName);
