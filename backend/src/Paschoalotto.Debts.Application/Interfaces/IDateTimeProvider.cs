namespace Paschoalotto.Debts.Application.Interfaces;

public interface IDateTimeProvider
{
    DateOnly Today { get; }
    DateTime UtcNow { get; }
}
