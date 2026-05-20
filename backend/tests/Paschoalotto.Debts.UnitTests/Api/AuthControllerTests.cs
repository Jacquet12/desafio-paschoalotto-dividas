using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Paschoalotto.Debts.Api.Controllers;
using Paschoalotto.Debts.Application.Interfaces;
using Paschoalotto.Debts.Application.UseCases.Auth;

namespace Paschoalotto.Debts.UnitTests.Api;

public class AuthControllerTests
{
    private readonly Mock<ILoginHandler> _handler = new();

    [Fact]
    public void Should_Return_200_Ok_When_Login_Is_Valid()
    {
        _handler
            .Setup(x => x.Handle(It.IsAny<LoginRequest>()))
            .Returns(new LoginResponse("token-123", 3600));

        var sut = new AuthController(_handler.Object);
        var result = sut.Login(new LoginRequest("admin", "admin123"));

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<LoginResponse>().Subject;
        body.AccessToken.Should().Be("token-123");
    }

    [Fact]
    public void Should_Return_401_Unauthorized_When_Login_Is_Invalid()
    {
        _handler
            .Setup(x => x.Handle(It.IsAny<LoginRequest>()))
            .Returns((LoginResponse?)null);

        var sut = new AuthController(_handler.Object);
        var result = sut.Login(new LoginRequest("admin", "wrong"));

        result.Should().BeOfType<UnauthorizedObjectResult>();
    }
}
