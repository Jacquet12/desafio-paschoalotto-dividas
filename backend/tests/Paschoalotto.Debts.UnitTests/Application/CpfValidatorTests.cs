using FluentAssertions;
using Paschoalotto.Debts.Application.Validators;

namespace Paschoalotto.Debts.UnitTests.Application;

public class CpfValidatorTests
{
    [Theory]
    [InlineData("123.456.789-01", "12345678901")]
    [InlineData("20813456762", "20813456762")]
    public void Should_Normalize_Valid_Cpf(string input, string expected)
    {
        var success = CpfValidator.TryNormalize(input, out var normalized, out var error);

        success.Should().BeTrue();
        error.Should().BeNull();
        normalized.Should().Be(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Should_Reject_Empty_Cpf(string input)
    {
        var success = CpfValidator.TryNormalize(input, out _, out var error);

        success.Should().BeFalse();
        error.Should().Contain("obrigatório");
    }

    [Theory]
    [InlineData("123")]
    [InlineData("123456789012")]
    public void Should_Reject_Invalid_Length(string input)
    {
        var success = CpfValidator.TryNormalize(input, out _, out var error);

        success.Should().BeFalse();
        error.Should().Be("CPF inválido.");
    }

    [Fact]
    public void Should_Reject_Cpf_With_All_Same_Digits()
    {
        var success = CpfValidator.TryNormalize("11111111111", out _, out var error);

        success.Should().BeFalse();
        error.Should().Be("CPF inválido.");
    }
}
