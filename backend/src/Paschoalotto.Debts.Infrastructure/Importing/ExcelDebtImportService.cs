using System.Globalization;
using ClosedXML.Excel;
using Microsoft.Extensions.Logging;
using Paschoalotto.Debts.Application.Importing;
using Paschoalotto.Debts.Infrastructure.Importing.Models;

namespace Paschoalotto.Debts.Infrastructure.Importing;

public class ExcelDebtImportService
{
    private readonly DebtSeedPersistence _persistence;
    private readonly ILogger<ExcelDebtImportService> _logger;

    public ExcelDebtImportService(DebtSeedPersistence persistence, ILogger<ExcelDebtImportService> logger)
    {
        _persistence = persistence;
        _logger = logger;
    }

    public async Task<SeedImportResult> ImportAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Arquivo Excel não encontrado: {filePath}");

        using var workbook = new XLWorkbook(filePath);
        var worksheet = workbook.Worksheets.First();
        var headerRow = worksheet.FirstRowUsed()
            ?? throw new InvalidOperationException("Planilha Excel sem cabeçalho.");

        var dataRows = worksheet.RowsUsed().Skip(1);
        var columnMap = BuildColumnMap(headerRow);
        var parsedRows = new List<ParsedDebtRow>();
        var skippedRows = 0;
        var rowNumber = 1;

        foreach (var row in dataRows)
        {
            rowNumber++;
            var columns = ReadRow(row, columnMap);

            if (!DebtRowParser.TryParseColumns(columns, out var parsed, out var error))
            {
                skippedRows++;
                _logger.LogWarning(
                    "Linha Excel {RowNumber} ignorada: {Error}",
                    rowNumber,
                    error);
                continue;
            }

            parsedRows.Add(parsed);
        }

        var result = await _persistence.PersistRowsAsync(parsedRows, "Excel", cancellationToken);
        return result with { SkippedRows = result.SkippedRows + skippedRows };
    }

    private static Dictionary<string, int> BuildColumnMap(IXLRow headerRow)
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var cell in headerRow.CellsUsed())
        {
            var name = cell.GetString().Trim();
            if (!string.IsNullOrWhiteSpace(name))
                map[name] = cell.Address.ColumnNumber;
        }

        return map;
    }

    private static List<string?> ReadRow(IXLRow row, IReadOnlyDictionary<string, int> columnMap)
    {
        string? Get(string columnName, bool isDateColumn) =>
            columnMap.TryGetValue(columnName, out var index)
                ? GetCellValue(row.Cell(index), isDateColumn)
                : null;

        return
        [
            Get("NOME", false),
            Get("CPF", false),
            Get("EMAIL", false),
            Get("TELEFONE", false),
            Get("PARCELA", false),
            Get("VALOR_ORIGINAL", false),
            Get("DATA_VENCIMENTO", true),
            Get("TAXA_ADMINISTRATIVA", false),
            Get("PRODUTO", false)
        ];
    }

    private static string? GetCellValue(IXLCell cell, bool isDateColumn)
    {
        if (cell.IsEmpty())
            return null;

        if (cell.DataType == XLDataType.DateTime)
            return cell.GetDateTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        if (cell.DataType == XLDataType.Number)
        {
            var number = cell.GetDouble();
            if (isDateColumn)
            {
                try
                {
                    return DateTime.FromOADate(number).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                }
                catch
                {
                    return number.ToString(CultureInfo.InvariantCulture);
                }
            }

            return number.ToString(CultureInfo.InvariantCulture);
        }

        return cell.GetFormattedString().Trim();
    }
}
