namespace EasyTrace.Time;

public interface IClockProvider
{
    /// <summary>
    /// Gets a <see cref="DateTime"/> object that is set to the current date and time on this computer,
    /// expressed as the Coordinated Universal Time (UTC).
    /// </summary>
    DateTime GetUtcNow();

    /// <summary>
    /// Gets the current number of ticks in the timer mechanism.
    /// </summary>
    TimeSpan GetTickNow();
}