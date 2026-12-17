namespace EasyTrace.Time;

public interface ITraceTimeProvider
{
    DateTimeAnchor GetDateTime();
}