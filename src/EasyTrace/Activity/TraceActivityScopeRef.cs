using System.Runtime.CompilerServices;
using EasyTrace.Activity.Context;
using EasyTrace.Attribute;

namespace EasyTrace.Activity;

public ref struct TraceActivityScopeRef(
    ContextLocal context,
    int version,
    TraceActivity? activity,
    TraceActivitySource source) : IDisposable
{
    private TraceActivity? _activity = activity;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetAttribute(in TraceAttributeFieldRef name, in TraceAttributeFieldRef field)
    {
        _activity?.Attributes.Add(name, field);
    }

    public void Dispose()
    {
        var activity = Interlocked.Exchange(ref _activity, null);
        if (activity is null)
        {
            return;
        }

        source.Stop(version, activity, context);
    }
}