using Paschoalotto.Debts.Application.Importing;

namespace Paschoalotto.Debts.Application.Interfaces;

public interface ISeedDataImportService
{
    Task<SeedImportResult> ImportSeedAsync(CancellationToken cancellationToken = default);
}
