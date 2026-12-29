using System.Diagnostics;
using System.Runtime.CompilerServices;
using EasyTrace.Activity;
using EasyTrace.Activity.Context;
using EasyTrace.Export.Batch.Buffer;

namespace EasyTrace;

public sealed class TraceActivitySourceLocal(IFactory<TraceActivity> factory, TraceActivitySource activitySource) : IDisposable
{
    private readonly ContextLocal _contextLocal = new(factory);

    public TraceActivityScope Start(
        [CallerMemberName] string operationName = "",
        ActivityKind kind = ActivityKind.Internal)
    {
        var (version, activity) = activitySource.Start(_contextLocal, operationName, kind);
        return new TraceActivityScope(_contextLocal, version, activity);
    }

    public void Dispose()
    {
        activitySource.Dispose();
    }
}