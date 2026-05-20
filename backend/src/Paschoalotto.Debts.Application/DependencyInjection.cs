using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Paschoalotto.Debts.Application.Interfaces;
using Paschoalotto.Debts.Application.Options;
using Paschoalotto.Debts.Application.UseCases.Auth;
using Paschoalotto.Debts.Application.UseCases.GetCustomerDebtsByCpf;

namespace Paschoalotto.Debts.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<CacheOptions>(configuration.GetSection(CacheOptions.SectionName));
        services.Configure<DataSeedOptions>(configuration.GetSection(DataSeedOptions.SectionName));
        services.AddScoped<IGetCustomerDebtsByCpfHandler, GetCustomerDebtsByCpfHandler>();
        services.AddScoped<ILoginHandler, LoginHandler>();
        return services;
    }
}
