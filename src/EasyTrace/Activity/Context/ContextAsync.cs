using EasyTrace.Export.Batch.Buffer;

namespace EasyTrace.Activity.Context;

public class ContextAsync(IFactory<TraceActivity> factory, bool useState) : ITraceActivityContext
{
    private readonly ContextAsyncState? _state = useState ? new ContextAsyncState(factory) : null;
    private readonly ContextAsyncLocal? _local = useState ? null : new ContextAsyncLocal(factory);

    public TraceActivity? Current
    {
        get => useState ? _state!.Current : _local!.Current;
        set
        {
            if (useState)
            {
                _state!.Current = value;
            }
            else
            {
                _local!.Current = value;
            }
        }
    }

    public ITraceActivityPool Pool => useState ? _state!.Pool : _local!.Pool;
}