using System.Diagnostics;
using System.Runtime.CompilerServices;
using EasyTrace.Activity;
using EasyTrace.Activity.Context;
using EasyTrace.Export.Batch.Buffer;

namespace EasyTrace;

public sealed class TraceActivitySourceAsync(bool useState, IFactory<TraceActivity> factory, TraceActivitySource activitySource) : IDisposable
{
    private readonly ContextAsync _context = new(factory, useState);
    
    public TraceActivityScopeAsync Start(
        [CallerMemberName] string operationName = "",
        ActivityKind kind = ActivityKind.Internal)
    {
        var (version, activity) = activitySource.Start(_context, operationName, kind);
        return new TraceActivityScopeAsync(_context, version, activity, activitySource);
    }

    public void Dispose()
    {
        activitySource.Dispose();
    }
}