namespace Paschoalotto.Debts.Application.Options;

public class DataSeedOptions
{
    public const string SectionName = "DataSeed";

    public string SourceType { get; set; } = "Excel";

    public string ExcelFilePath { get; set; } = "DataSeed/BASE CLIENTES_DIVIDAS.xlsx";

    public string CsvFilePath { get; set; } = "DataSeed/clientes_dividas.csv";

    public bool PreferExcel => string.Equals(SourceType, "Excel", StringComparison.OrdinalIgnoreCase);
}
