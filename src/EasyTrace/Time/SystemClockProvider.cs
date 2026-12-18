using System.Diagnostics;

namespace EasyTrace.Time;

public class SystemClockProvider : IClockProvider
{
    /// <summary>
    /// Gets a <see cref="DateTime"/> object that is set to the current date and time on this computer,
    /// expressed as the Coordinated Universal Time (UTC).
    /// </summary>
    public DateTime GetUtcNow() => DateTime.UtcNow;
    
    /// <summary>
    /// Gets the current number of ticks in the timer mechanism.
    /// </summary>
    public TimeSpan GetTickNow() => TimeSpan.FromTicks(Stopwatch.GetTimestamp());
}