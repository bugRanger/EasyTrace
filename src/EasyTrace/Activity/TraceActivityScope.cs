using System.Runtime.CompilerServices;
using EasyTrace.Activity.Context;
using EasyTrace.Attribute;

namespace EasyTrace.Activity;

public ref struct TraceActivityScope(ContextLocal context, int version, TraceActivity? activity) : IDisposable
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
        activity?.Source.Stop(version, activity, context);
    }
}