using Microsoft.Extensions.Logging;
using Paschoalotto.Debts.Application.Importing;

namespace Paschoalotto.Debts.Infrastructure.Importing;

public class CsvDebtImportService
{
    private readonly DebtSeedPersistence _persistence;
    private readonly ILogger<CsvDebtImportService> _logger;

    public CsvDebtImportService(DebtSeedPersistence persistence, ILogger<CsvDebtImportService> logger)
    {
        _persistence = persistence;
        _logger = logger;
    }

    public async Task<SeedImportResult> ImportAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Arquivo CSV não encontrado: {filePath}");

        var lines = await File.ReadAllLinesAsync(filePath, cancellationToken);
        var parsedRows = new List<Models.ParsedDebtRow>();
        var skippedRows = 0;

        foreach (var line in lines)
        {
            if (DebtRowParser.IsHeaderRow(line))
                continue;

            if (!DebtRowParser.TryParseRow(line, out var parsed, out var error))
            {
                skippedRows++;
                _logger.LogWarning("Linha CSV ignorada: {Error}. Conteúdo: {Line}", error, line);
                continue;
            }

            parsedRows.Add(parsed);
        }

        var result = await _persistence.PersistRowsAsync(parsedRows, "CSV", cancellationToken);
        return result with { SkippedRows = result.SkippedRows + skippedRows };
    }
}
