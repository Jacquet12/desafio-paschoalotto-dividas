using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Paschoalotto.Debts.Application.Interfaces;
using Paschoalotto.Debts.Domain.Services;
using Paschoalotto.Debts.Infrastructure.Auth;
using Paschoalotto.Debts.Infrastructure.Cache;
using Paschoalotto.Debts.Infrastructure.Persistence;
using Paschoalotto.Debts.Infrastructure.Importing;
using Paschoalotto.Debts.Infrastructure.Persistence.Repositories;
using Paschoalotto.Debts.Infrastructure.Time;

namespace Paschoalotto.Debts.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddMemoryCache();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<DebtSeedPersistence>();
        services.AddScoped<ExcelDebtImportService>();
        services.AddScoped<CsvDebtImportService>();
        services.AddScoped<ISeedDataImportService, SeedDataImportService>();
        services.AddScoped<DatabaseInitializer>();
        services.AddSingleton<ICacheService, MemoryCacheService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddSingleton<DebtCalculationService>();

        return services;
    }
}
