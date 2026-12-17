using System.Diagnostics;

namespace EasyTrace.Time;

public class SystemClockProvider : IClockProvider
{
    public DateTime GetUtcNow() => DateTime.UtcNow;
    public TimeSpan GetTimestamp() => TimeSpan.FromTicks(Stopwatch.GetTimestamp());
}