using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Paschoalotto.Debts.Application.DTOs;
using Paschoalotto.Debts.Application.Interfaces;
using Paschoalotto.Debts.Application.Options;
using Paschoalotto.Debts.Application.UseCases.GetCustomerDebtsByCpf;
using Paschoalotto.Debts.Domain.Entities;
using Paschoalotto.Debts.Domain.Services;
using Paschoalotto.Debts.Domain.ValueObjects;

namespace Paschoalotto.Debts.UnitTests.Application;

public class GetCustomerDebtsByCpfHandlerTests
{
    private readonly Mock<ICustomerRepository> _customerRepository = new();
    private readonly Mock<ICacheService> _cacheService = new();
    private readonly Mock<IDateTimeProvider> _dateTimeProvider = new();
    private readonly DebtCalculationService _calculationService = new();

    public GetCustomerDebtsByCpfHandlerTests()
    {
        _dateTimeProvider.Setup(x => x.Today).Returns(new DateOnly(2026, 5, 19));
    }

    [Fact]
    public async Task Should_Return_Data_From_Cache_When_Cache_Exists()
    {
        var cached = new CustomerDebtsResponse { CustomerName = "Cached", Cpf = "12345678901" };
        _cacheService
            .Setup(x => x.GetAsync<CustomerDebtsResponse>("debts:12345678901", It.IsAny<CancellationToken>()))
            .ReturnsAsync(cached);

        var sut = CreateSut();
        var result = await sut.HandleAsync(new GetCustomerDebtsByCpfQuery("123.456.789-01"));

        result.IsInvalidCpf.Should().BeFalse();
        result.Response.Data.Should().BeEquivalentTo(cached);
        _customerRepository.Verify(
            x => x.GetByCpfWithDebtsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Should_Query_Database_When_Cache_Does_Not_Exist()
    {
        _cacheService
            .Setup(x => x.GetAsync<CustomerDebtsResponse>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerDebtsResponse?)null);

        var customer = BuildCustomer("12345678901");
        _customerRepository
            .Setup(x => x.GetByCpfWithDebtsAsync("12345678901", It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var sut = CreateSut();
        await sut.HandleAsync(new GetCustomerDebtsByCpfQuery("12345678901"));

        _customerRepository.Verify(
            x => x.GetByCpfWithDebtsAsync("12345678901", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Should_Save_Result_In_Cache_Using_Configured_Duration()
    {
        _cacheService
            .Setup(x => x.GetAsync<CustomerDebtsResponse>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerDebtsResponse?)null);

        var customer = BuildCustomer("12345678901");
        _customerRepository
            .Setup(x => x.GetByCpfWithDebtsAsync("12345678901", It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var sut = CreateSut(cacheDurationMinutes: 15);
        await sut.HandleAsync(new GetCustomerDebtsByCpfQuery("12345678901"));

        _cacheService.Verify(x => x.SetAsync(
            "debts:12345678901",
            It.IsAny<CustomerDebtsResponse>(),
            TimeSpan.FromMinutes(15),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Use_Default_Cache_Duration_When_Configuration_Is_Invalid()
    {
        _cacheService
            .Setup(x => x.GetAsync<CustomerDebtsResponse>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerDebtsResponse?)null);

        var customer = BuildCustomer("12345678901");
        _customerRepository
            .Setup(x => x.GetByCpfWithDebtsAsync("12345678901", It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var sut = CreateSut(cacheDurationMinutes: 0);
        await sut.HandleAsync(new GetCustomerDebtsByCpfQuery("12345678901"));

        _cacheService.Verify(x => x.SetAsync(
            "debts:12345678901",
            It.IsAny<CustomerDebtsResponse>(),
            TimeSpan.FromMinutes(20),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Mark_Invalid_Cpf_When_Cpf_Is_Empty()
    {
        var sut = CreateSut();
        var result = await sut.HandleAsync(new GetCustomerDebtsByCpfQuery(""));

        result.IsInvalidCpf.Should().BeTrue();
        result.Response.Success.Should().BeFalse();
        result.Response.Message.Should().Contain("obrigatório");
    }

    [Fact]
    public async Task Should_Mark_Invalid_Cpf_When_All_Digits_Are_Equal()
    {
        var sut = CreateSut();
        var result = await sut.HandleAsync(new GetCustomerDebtsByCpfQuery("00000000000"));

        result.IsInvalidCpf.Should().BeTrue();
        result.Response.Success.Should().BeFalse();
        result.Response.Message.Should().Be("CPF inválido.");
    }

    [Fact]
    public async Task Should_Return_Empty_List_When_Customer_Does_Not_Exist()
    {
        _cacheService
            .Setup(x => x.GetAsync<CustomerDebtsResponse>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerDebtsResponse?)null);

        _customerRepository
            .Setup(x => x.GetByCpfWithDebtsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        var sut = CreateSut();
        var result = await sut.HandleAsync(new GetCustomerDebtsByCpfQuery("12345678901"));

        result.IsInvalidCpf.Should().BeFalse();
        result.Response.Success.Should().BeTrue();
        result.Response.Data!.Debts.Should().BeEmpty();
    }

    private GetCustomerDebtsByCpfHandler CreateSut(int cacheDurationMinutes = 20) =>
        new(
            _customerRepository.Object,
            _cacheService.Object,
            _dateTimeProvider.Object,
            _calculationService,
            Options.Create(new CacheOptions { DurationMinutes = cacheDurationMinutes }),
            Mock.Of<ILogger<GetCustomerDebtsByCpfHandler>>());

    private static Customer BuildCustomer(string cpf)
    {
        var debt = new Debt(Guid.NewGuid(), Guid.NewGuid(), "Produto Financeiro", 1, 100m,
            new DateOnly(2025, 1, 1), 10m);
        return new Customer(Guid.NewGuid(), "João", Cpf.Create(cpf), "a@b.com", "11999999999", [debt]);
    }
}
