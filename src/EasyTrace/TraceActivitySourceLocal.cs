using System.Diagnostics;
using System.Runtime.CompilerServices;
using EasyTrace.Activity;
using EasyTrace.Activity.Context;
using EasyTrace.Export.Batch.Buffer;

namespace EasyTrace;

public sealed class TraceActivitySourceLocal(ContextLocal contextLocal, TraceActivitySource activitySource) : IDisposable
{
    public TraceActivityScopeRef Start(
        [CallerMemberName] string operationName = "",
        ActivityKind kind = ActivityKind.Internal)
    {
        var (version, activity) = activitySource.Start(contextLocal, operationName, kind);
        return new TraceActivityScopeRef(contextLocal, version, activity, activitySource);
    }

    public void Dispose()
    {
        activitySource.Dispose();
    }
}