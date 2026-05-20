using System.Text.RegularExpressions;
using Paschoalotto.Debts.Domain.Exceptions;

namespace Paschoalotto.Debts.Domain.ValueObjects;

public sealed partial class Cpf : IEquatable<Cpf>
{
    public string Value { get; }

    private Cpf(string value) => Value = value;

    public static Cpf Create(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new InvalidCpfException("CPF é obrigatório.");

        var digits = DigitsOnly().Replace(raw, string.Empty);

        if (digits.Length != 11)
            throw new InvalidCpfException("CPF deve conter 11 dígitos.");

        return new Cpf(digits);
    }

    public static string Normalize(string? raw) =>
        string.IsNullOrWhiteSpace(raw) ? string.Empty : DigitsOnly().Replace(raw, string.Empty);

    public string ToMasked() =>
        $"***.***.**-{Value[^2..]}";

    public bool Equals(Cpf? other) =>
        other is not null && Value == other.Value;

    public override bool Equals(object? obj) => obj is Cpf cpf && Equals(cpf);

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => Value;

    [GeneratedRegex(@"\D")]
    private static partial Regex DigitsOnly();
}
