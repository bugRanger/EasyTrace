using EasyTrace.Time;

namespace EasyTrace.Tests.TestData;

public class MoqClockProvider : IClockProvider
{
    private readonly DateTime _startTime = new(2000, 1, 1);

    private long _ticks = -300;
    private const long TickStep = 100;

    public DateTime GetUtcNow() => _startTime.Add(GetTimestamp());

    public TimeSpan GetTimestamp()
    {
        Advance();
        return new TimeSpan(_ticks);
    }

    public void Advance() => _ticks += TickStep;
}