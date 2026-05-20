using Paschoalotto.Debts.Domain.ValueObjects;

namespace Paschoalotto.Debts.Application.Validators;

public static class CpfValidator
{
    public static bool TryNormalize(string? raw, out string normalized, out string? error)
    {
        normalized = Cpf.Normalize(raw);
        error = null;

        if (string.IsNullOrWhiteSpace(normalized))
        {
            error = "CPF é obrigatório.";
            return false;
        }

        if (normalized.Length != 11)
        {
            error = "CPF inválido.";
            return false;
        }

        if (HasAllSameDigits(normalized))
        {
            error = "CPF inválido.";
            return false;
        }

        return true;
    }

    private static bool HasAllSameDigits(string cpf) =>
        cpf.Distinct().Count() == 1;
}
