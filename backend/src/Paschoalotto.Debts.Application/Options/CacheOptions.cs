namespace Paschoalotto.Debts.Application.Options;

public class CacheOptions
{
    public const string SectionName = "Cache";

    public int DurationMinutes { get; set; } = 20;

    public TimeSpan Duration =>
        TimeSpan.FromMinutes(DurationMinutes > 0 ? DurationMinutes : 20);
}
