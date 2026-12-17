namespace EasyTrace.Time;

public interface IClockProvider
{
    DateTime GetUtcNow();
    TimeSpan GetTimestamp();
}