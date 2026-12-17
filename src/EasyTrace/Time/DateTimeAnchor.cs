using System.Runtime.InteropServices;

namespace EasyTrace.Time;

[StructLayout(LayoutKind.Sequential)]
public readonly struct DateTimeAnchor(TimeSpan timestamp, DateTime dateTime)
{
    public static readonly DateTimeAnchor MinValue = new(TimeSpan.Zero, DateTime.MinValue);

    public readonly DateTime DateTime = dateTime;
    public readonly TimeSpan Timestamp = timestamp;

    public TimeSpan GetElapsedTime(DateTime dateTime)
    {
        return DateTime - dateTime;
    }

    public TimeSpan GetElapsedTime(TimeSpan timeSpan)
    {
        return Timestamp - timeSpan;
    }
}