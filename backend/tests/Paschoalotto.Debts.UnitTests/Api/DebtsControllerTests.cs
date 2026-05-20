using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Paschoalotto.Debts.Api.Controllers;
using Paschoalotto.Debts.Application.DTOs;
using Paschoalotto.Debts.Application.Interfaces;
using Paschoalotto.Debts.Application.UseCases.GetCustomerDebtsByCpf;

namespace Paschoalotto.Debts.UnitTests.Api;

public class DebtsControllerTests
{
    private readonly Mock<IGetCustomerDebtsByCpfHandler> _handler = new();

    [Fact]
    public async Task Should_Return_200_Ok_When_Query_Succeeds()
    {
        var response = ApiResponse<CustomerDebtsResponse>.Ok(
            new CustomerDebtsResponse { CustomerName = "Brayan", Cpf = "20813456762" },
            "Dívidas encontradas com sucesso.");

        _handler
            .Setup(x => x.HandleAsync(It.IsAny<GetCustomerDebtsByCpfQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetCustomerDebtsByCpfResult(response));

        var sut = new DebtsController(_handler.Object);
        var result = await sut.GetByCpf("20813456762", CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<CustomerDebtsResponse>>().Subject;
        body.Success.Should().BeTrue();
        body.Data!.CustomerName.Should().Be("Brayan");
    }

    [Fact]
    public async Task Should_Return_400_BadRequest_When_Cpf_Is_Invalid()
    {
        var response = ApiResponse<CustomerDebtsResponse>.Fail("CPF inválido.");

        _handler
            .Setup(x => x.HandleAsync(It.IsAny<GetCustomerDebtsByCpfQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetCustomerDebtsByCpfResult(response, IsInvalidCpf: true));

        var sut = new DebtsController(_handler.Object);
        var result = await sut.GetByCpf("00000000000", CancellationToken.None);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var body = badRequest.Value.Should().BeOfType<ApiResponse<CustomerDebtsResponse>>().Subject;
        body.Success.Should().BeFalse();
        body.Message.Should().Be("CPF inválido.");
        body.Data.Should().BeNull();
    }
}
