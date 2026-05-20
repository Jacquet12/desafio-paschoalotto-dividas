namespace Paschoalotto.Debts.Application.Importing;

public record SeedImportResult(
    int CustomersImported,
    int DebtsImported,
    int SkippedRows,
    string Source);
