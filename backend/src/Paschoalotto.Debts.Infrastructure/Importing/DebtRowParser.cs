using System.Globalization;
using Paschoalotto.Debts.Infrastructure.Importing.Models;

namespace Paschoalotto.Debts.Infrastructure.Importing;

public static class DebtRowParser
{
    public const string DefaultProductName = "Produto Financeiro";

    public static string NormalizeCpf(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        return new string(value.Where(char.IsDigit).ToArray());
    }

    public static bool TryParseDecimal(object? value, out decimal result)
    {
        result = 0m;
        if (value is null)
            return false;

        if (value is decimal decimalValue)
        {
            result = decimalValue;
            return true;
        }

        if (value is double doubleValue)
        {
            result = Convert.ToDecimal(doubleValue);
            return true;
        }

        if (value is int or long or float)
        {
            result = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
            return true;
        }

        var text = value.ToString()?.Trim();
        if (string.IsNullOrWhiteSpace(text))
            return false;

        var normalized = text.Replace(" ", string.Empty);
        if (normalized.Contains(',') && normalized.Contains('.'))
            normalized = normalized.Replace(".", string.Empty).Replace(',', '.');

        normalized = normalized.Replace(',', '.');

        return decimal.TryParse(
            normalized,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out result);
    }

    public static bool TryParseDate(object? value, out DateOnly result)
    {
        result = default;
        if (value is null)
            return false;

        if (value is DateTime dateTime)
        {
            result = DateOnly.FromDateTime(dateTime);
            return true;
        }

        if (value is DateOnly dateOnly)
        {
            result = dateOnly;
            return true;
        }

        if (value is double or decimal or int or long)
        {
            try
            {
                var oleDate = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                result = DateOnly.FromDateTime(DateTime.FromOADate(oleDate));
                return true;
            }
            catch
            {
                return false;
            }
        }

        var text = value.ToString()?.Trim();
        if (string.IsNullOrWhiteSpace(text))
            return false;

        string[] formats = ["yyyy-MM-dd", "dd/MM/yyyy", "dd-MM-yyyy"];

        if (DateOnly.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            return true;

        return DateOnly.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
    }

    public static bool IsHeaderRow(string line) =>
        line.Contains("CPF", StringComparison.OrdinalIgnoreCase)
        && line.Contains("NOME", StringComparison.OrdinalIgnoreCase);

    public static bool TryParseColumns(
        IReadOnlyList<string?> columns,
        out ParsedDebtRow row,
        out string? error)
    {
        row = default!;
        error = null;

        if (columns.Count < 8)
        {
            error = "Número de colunas insuficiente.";
            return false;
        }

        var cpf = NormalizeCpf(columns[1]);
        if (cpf.Length != 11)
        {
            error = "CPF inválido.";
            return false;
        }

        if (!int.TryParse(columns[4]?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var installment)
            || installment <= 0)
        {
            error = "Parcela inválida.";
            return false;
        }

        if (!TryParseDecimal(columns[5], out var originalAmount) || originalAmount <= 0)
        {
            error = "Valor original inválido.";
            return false;
        }

        if (!TryParseDate(columns[6], out var dueDate))
        {
            error = "Data de vencimento inválida.";
            return false;
        }

        if (!TryParseDecimal(columns[7], out var administrativeFee) || administrativeFee < 0)
        {
            error = "Taxa administrativa inválida.";
            return false;
        }

        var productName = columns.Count > 8 && !string.IsNullOrWhiteSpace(columns[8])
            ? columns[8]!.Trim()
            : DefaultProductName;

        row = new ParsedDebtRow(
            columns[0]?.Trim() ?? string.Empty,
            cpf,
            string.IsNullOrWhiteSpace(columns[2]) ? null : columns[2]!.Trim(),
            string.IsNullOrWhiteSpace(columns[3]) ? null : columns[3]!.Trim(),
            installment,
            originalAmount,
            dueDate,
            administrativeFee,
            productName);

        return true;
    }

    public static bool TryParseRow(string line, out ParsedDebtRow row, out string? error)
    {
        row = default!;
        error = null;

        if (string.IsNullOrWhiteSpace(line))
        {
            error = "Linha vazia.";
            return false;
        }

        return TryParseColumns(SplitCsvLine(line), out row, out error);
    }

    public static string[] SplitCsvLine(string line)
    {
        var values = new List<string>();
        var current = new System.Text.StringBuilder();
        var inQuotes = false;

        foreach (var character in line)
        {
            if (character == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (character == ',' && !inQuotes)
            {
                values.Add(current.ToString().Trim());
                current.Clear();
                continue;
            }

            current.Append(character);
        }

        values.Add(current.ToString().Trim());
        return values.ToArray();
    }
}
