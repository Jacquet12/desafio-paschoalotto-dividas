using FluentAssertions;
using Paschoalotto.Debts.Infrastructure.Importing;

namespace Paschoalotto.Debts.UnitTests.Infrastructure;

public class DebtRowParserTests
{
    [Theory]
    [InlineData("123.456.789-01", "12345678901")]
    [InlineData("20813456762", "20813456762")]
    public void Should_Normalize_Cpf(string input, string expected)
    {
        DebtRowParser.NormalizeCpf(input).Should().Be(expected);
    }

    [Fact]
    public void Should_Parse_Row_With_Default_Product_When_Product_Is_Empty()
    {
        var line = "Brayan Borges,20813456762,luna@example.net,11999999999,1,699.71,2025-10-03,39.67,";

        var success = DebtRowParser.TryParseRow(line, out var row, out var error);

        success.Should().BeTrue();
        error.Should().BeNull();
        row.ProductName.Should().Be(DebtRowParser.DefaultProductName);
    }

    [Fact]
    public void Should_Parse_Decimal_With_Comma()
    {
        DebtRowParser.TryParseDecimal("650,00", out var value).Should().BeTrue();
        value.Should().Be(650m);
    }

    [Fact]
    public void Should_Parse_Date_In_Brazilian_Format()
    {
        DebtRowParser.TryParseDate("03/10/2025", out var date).Should().BeTrue();
        date.Should().Be(new DateOnly(2025, 10, 3));
    }

    [Fact]
    public void Should_Parse_Excel_Serial_Date()
    {
        DebtRowParser.TryParseDate(45872d, out var date).Should().BeTrue();
        date.Year.Should().Be(2025);
    }

    [Fact]
    public void Should_Reject_Invalid_Row_Without_Throwing()
    {
        var success = DebtRowParser.TryParseRow("invalid,line", out _, out var error);

        success.Should().BeFalse();
        error.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Should_Parse_Multiple_Rows_For_Same_Cpf()
    {
        var line1 = "Brayan Borges,20813456762,luna@example.net,11999999999,1,699.71,2025-10-03,39.67,Produto Financeiro";
        var line2 = "Brayan Borges,20813456762,luna@example.net,11999999999,2,650.00,2025-11-03,38.50,Produto Financeiro";

        DebtRowParser.TryParseRow(line1, out var row1, out _).Should().BeTrue();
        DebtRowParser.TryParseRow(line2, out var row2, out _).Should().BeTrue();

        row1.Cpf.Should().Be(row2.Cpf);
        row1.InstallmentNumber.Should().Be(1);
        row2.InstallmentNumber.Should().Be(2);
    }
}
