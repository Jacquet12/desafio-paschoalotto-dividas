using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Paschoalotto.Debts.Application.DTOs;
using Paschoalotto.Debts.Application.Interfaces;
using Paschoalotto.Debts.Application.Options;
using Paschoalotto.Debts.Application.Validators;
using Paschoalotto.Debts.Domain.Services;
using Paschoalotto.Debts.Domain.ValueObjects;

namespace Paschoalotto.Debts.Application.UseCases.GetCustomerDebtsByCpf;

public class GetCustomerDebtsByCpfHandler : IGetCustomerDebtsByCpfHandler
{
    private readonly ICustomerRepository _customerRepository;
    private readonly ICacheService _cacheService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly DebtCalculationService _calculationService;
    private readonly CacheOptions _cacheOptions;
    private readonly ILogger<GetCustomerDebtsByCpfHandler> _logger;

    public GetCustomerDebtsByCpfHandler(
        ICustomerRepository customerRepository,
        ICacheService cacheService,
        IDateTimeProvider dateTimeProvider,
        DebtCalculationService calculationService,
        IOptions<CacheOptions> cacheOptions,
        ILogger<GetCustomerDebtsByCpfHandler> logger)
    {
        _customerRepository = customerRepository;
        _cacheService = cacheService;
        _dateTimeProvider = dateTimeProvider;
        _calculationService = calculationService;
        _cacheOptions = cacheOptions.Value;
        _logger = logger;
    }

    public async Task<GetCustomerDebtsByCpfResult> HandleAsync(
        GetCustomerDebtsByCpfQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!CpfValidator.TryNormalize(query.Cpf, out var cpf, out var error))
        {
            return new GetCustomerDebtsByCpfResult(
                ApiResponse<CustomerDebtsResponse>.Fail(error!),
                IsInvalidCpf: true);
        }

        var maskedCpf = MaskCpf(cpf);
        var cacheKey = $"debts:{cpf}";
        var cached = await _cacheService.GetAsync<CustomerDebtsResponse>(cacheKey, cancellationToken);

        if (cached is not null)
        {
            _logger.LogInformation("Cache hit para CPF {MaskedCpf}", maskedCpf);
            return new GetCustomerDebtsByCpfResult(
                ApiResponse<CustomerDebtsResponse>.Ok(cached, "Dívidas encontradas com sucesso (cache)."));
        }

        _logger.LogInformation("Cache miss para CPF {MaskedCpf}", maskedCpf);

        var customer = await _customerRepository.GetByCpfWithDebtsAsync(cpf, cancellationToken);
        if (customer is null || customer.Debts.Count == 0)
        {
            var empty = new CustomerDebtsResponse
            {
                CustomerName = customer?.Name ?? string.Empty,
                Cpf = cpf,
                Debts = []
            };
            return new GetCustomerDebtsByCpfResult(
                ApiResponse<CustomerDebtsResponse>.Ok(empty, "Nenhuma dívida encontrada para o CPF informado."));
        }

        var referenceDate = _dateTimeProvider.Today;
        var summaries = customer.Debts
            .GroupBy(d => d.ProductName)
            .Select(group =>
            {
                var items = group.Select(debt =>
                {
                    var calc = _calculationService.Calculate(debt, referenceDate);
                    return new DebtDetailResponse
                    {
                        ProductName = debt.ProductName,
                        InstallmentNumber = debt.InstallmentNumber,
                        DueDate = debt.DueDate,
                        OriginalAmount = debt.OriginalAmount,
                        FineAmount = calc.FineAmount,
                        InterestAmount = calc.InterestAmount,
                        AdministrativeFee = debt.AdministrativeFee,
                        DaysOverdue = calc.DaysOverdue,
                        UpdatedAmount = calc.UpdatedAmount
                    };
                }).ToList();

                return new DebtSummaryResponse
                {
                    ProductName = group.Key,
                    TotalUpdatedAmount = _calculationService.SumUpdatedAmounts(
                        items.Select(i => i.UpdatedAmount)),
                    Items = items
                };
            })
            .ToList();

        var response = new CustomerDebtsResponse
        {
            CustomerName = customer.Name,
            Cpf = customer.Cpf.Value,
            Debts = summaries
        };

        var cacheDuration = _cacheOptions.Duration;
        await _cacheService.SetAsync(cacheKey, response, cacheDuration, cancellationToken);

        _logger.LogInformation(
            "Cache set para CPF {MaskedCpf} com duração de {DurationMinutes} minuto(s)",
            maskedCpf,
            cacheDuration.TotalMinutes);

        return new GetCustomerDebtsByCpfResult(
            ApiResponse<CustomerDebtsResponse>.Ok(response, "Dívidas encontradas com sucesso."));
    }

    private static string MaskCpf(string cpf)
    {
        if (cpf.Length != 11)
            return "***.***.***-**";

        return Cpf.Create(cpf).ToMasked();
    }
}
