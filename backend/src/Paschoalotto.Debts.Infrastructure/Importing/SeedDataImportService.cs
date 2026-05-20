using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Paschoalotto.Debts.Application.Importing;
using Paschoalotto.Debts.Application.Interfaces;
using Paschoalotto.Debts.Application.Options;

namespace Paschoalotto.Debts.Infrastructure.Importing;

public class SeedDataImportService : ISeedDataImportService
{
    private readonly ExcelDebtImportService _excelImportService;
    private readonly CsvDebtImportService _csvImportService;
    private readonly DataSeedOptions _options;
    private readonly ILogger<SeedDataImportService> _logger;

    public SeedDataImportService(
        ExcelDebtImportService excelImportService,
        CsvDebtImportService csvImportService,
        IOptions<DataSeedOptions> options,
        ILogger<SeedDataImportService> logger)
    {
        _excelImportService = excelImportService;
        _csvImportService = csvImportService;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<SeedImportResult> ImportSeedAsync(CancellationToken cancellationToken = default)
    {
        var excelPath = ResolvePath(_options.ExcelFilePath);
        var csvPath = ResolvePath(_options.CsvFilePath);

        if (_options.PreferExcel && File.Exists(excelPath))
        {
            _logger.LogInformation("Importando seed a partir do Excel: {Path}", excelPath);
            return await _excelImportService.ImportAsync(excelPath, cancellationToken);
        }

        if (File.Exists(excelPath))
        {
            _logger.LogInformation("Importando seed a partir do Excel: {Path}", excelPath);
            return await _excelImportService.ImportAsync(excelPath, cancellationToken);
        }

        if (File.Exists(csvPath))
        {
            _logger.LogWarning(
                "Arquivo Excel não encontrado em {ExcelPath}. Utilizando CSV como fallback: {CsvPath}",
                excelPath,
                csvPath);
            return await _csvImportService.ImportAsync(csvPath, cancellationToken);
        }

        throw new FileNotFoundException(
            $"Nenhum arquivo de seed encontrado. Excel: {excelPath}; CSV: {csvPath}");
    }

    private static string ResolvePath(string configuredPath) =>
        Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(AppContext.BaseDirectory, configuredPath);
}
