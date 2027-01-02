using System.Diagnostics;
using System.Runtime.CompilerServices;
using EasyTrace.Activity;
using EasyTrace.Activity.Context;
using EasyTrace.Export.Batch.Buffer;

namespace EasyTrace;

public sealed class TraceActivitySourceAsync(ContextAsync contextAsync, TraceActivitySource activitySource) : IDisposable
{
    public TraceActivityScope Start(
        [CallerMemberName] string operationName = "",
        ActivityKind kind = ActivityKind.Internal)
    {
        var (version, activity) = activitySource.Start(contextAsync, operationName, kind);
        return new TraceActivityScope(contextAsync, version, activity, activitySource);
    }

    public void Dispose()
    {
        activitySource.Dispose();
    }
}