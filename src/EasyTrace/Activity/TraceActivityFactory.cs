using EasyTrace.Export.Batch.Buffer;

namespace EasyTrace.Activity;

public sealed class TraceActivityFactory(TraceActivityLimits limits) : IFactory<TraceActivity>
{
    public TraceActivity Create()
    {
        return new TraceActivity(limits);
    }
}