using EasyTrace.Activity.Pool;
using EasyTrace.Export.Batch.Buffer;

namespace EasyTrace.Activity.Context;

public class ContextLocal(IFactory<TraceActivity> factory) : ITraceActivityContext
{
    private readonly ThreadLocal<ActivityContext> _contextThreadLocal = new(() => new ActivityContext(factory));

    public TraceActivity? Current
    {
        get => _contextThreadLocal.Value!.Current;
        set => _contextThreadLocal.Value!.Current = value;
    }

    public ITraceActivityPool Pool => _contextThreadLocal.Value!.Pool;
}

internal class ActivityContext(IFactory<TraceActivity> factory) : ITraceActivityContext
{
    public TraceActivity? Current { get; set; }

    public ITraceActivityPool Pool { get; } = new UnboundedQueue(256, factory);
}