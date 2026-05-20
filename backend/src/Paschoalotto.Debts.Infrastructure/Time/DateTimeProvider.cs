using Paschoalotto.Debts.Application.Interfaces;

namespace Paschoalotto.Debts.Infrastructure.Time;

public class DateTimeProvider : IDateTimeProvider
{
    public DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);
    public DateTime UtcNow => DateTime.UtcNow;
}
