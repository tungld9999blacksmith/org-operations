using HRM.Platform.Abstractions.Time;

namespace HRM.Platform.Infrastructure.Time;

internal sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
