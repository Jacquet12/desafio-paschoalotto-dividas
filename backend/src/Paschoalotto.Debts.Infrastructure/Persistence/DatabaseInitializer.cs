using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Paschoalotto.Debts.Application.Interfaces;

namespace Paschoalotto.Debts.Infrastructure.Persistence;

public class DatabaseInitializer
{
    private readonly AppDbContext _context;
    private readonly ISeedDataImportService _seedImportService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(
        AppDbContext context,
        ISeedDataImportService seedImportService,
        IConfiguration configuration,
        ILogger<DatabaseInitializer> logger)
    {
        _context = context;
        _seedImportService = seedImportService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (!_configuration.GetValue("Database:ApplyMigrationsOnStartup", false))
            return;

        await _context.Database.MigrateAsync(cancellationToken);
        _logger.LogInformation("Migrations do banco de dados aplicadas com sucesso.");

        if (!_configuration.GetValue("Database:SeedOnStartup", false)
            && !_configuration.GetValue("Database:SeedFromCsvOnStartup", false))
            return;

        if (await _context.Customers.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Seed ignorado: já existem clientes no banco.");
            return;
        }

        var result = await _seedImportService.ImportSeedAsync(cancellationToken);

        _logger.LogInformation(
            "Seed via {Source} concluído. Clientes importados: {Customers}. Dívidas importadas: {Debts}. Linhas ignoradas: {Skipped}.",
            result.Source,
            result.CustomersImported,
            result.DebtsImported,
            result.SkippedRows);
    }
}
