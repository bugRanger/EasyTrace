using System.Diagnostics;

namespace EasyTrace.Time;

public class TimeProvider : ITraceTimeProvider
{
    private readonly DateTime _startTimeInUtc = DateTime.UtcNow;
    private readonly long _startTimestamp = Stopwatch.GetTimestamp();

    public DateTimeAnchor GetDateTime()
    {
        var timestamp = Stopwatch.GetTimestamp();
        var elapsedTime = Stopwatch.GetElapsedTime(_startTimestamp, timestamp);
        return new DateTimeAnchor(TimeSpan.FromTicks(timestamp), _startTimeInUtc.Add(elapsedTime));
    }
}

