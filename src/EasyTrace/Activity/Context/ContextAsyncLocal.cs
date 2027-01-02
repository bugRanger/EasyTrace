using EasyTrace.Activity.Pool;
using EasyTrace.Export.Batch.Buffer;

namespace EasyTrace.Activity.Context;

public class ContextAsyncLocal(IFactory<TraceActivity> factory) : ITraceActivityContext
{
    private readonly AsyncLocal<TraceActivity?> _current = new();


    public TraceActivity? Current
    {
        get => _current.Value;
        set => _current.Value = value;
    }

    public ITraceActivityPool Pool { get; } = new DefaultObjectPool(factory);
}