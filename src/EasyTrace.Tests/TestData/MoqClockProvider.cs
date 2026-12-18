using EasyTrace.Time;

namespace EasyTrace.Tests.TestData;

public class MoqClockProvider(bool frozen = false) : IClockProvider
{
    private DateTime _startTime = new(2000, 1, 1);

    private const long TickStep = 100;
    private long _monotonicTicks = frozen ? 0 : -300;
    private bool _freezyTicks = frozen;

    public DateTime GetUtcNow() => _startTime.Add(GetTickNow());

    public TimeSpan GetTickNow() => new(_freezyTicks ? _monotonicTicks : _monotonicTicks += TickStep);

    public void AdvanceTime(TimeSpan value) => _startTime += value;

    public void AdvanceTick(TimeSpan value)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, TimeSpan.Zero);
        _monotonicTicks += value.Ticks;
    }

    public void Frozen() => _freezyTicks = true;

    public void Unfrozen() => _freezyTicks = false;
}