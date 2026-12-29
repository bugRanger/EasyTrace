using System.Runtime.CompilerServices;
using EasyTrace.Attribute;

namespace EasyTrace.Activity;

public struct TraceActivityScope : IDisposable
{
    private readonly int _version;
    private TraceActivity? _activity;

    public TraceActivityScope(int version, TraceActivity? activity)
    {
        _version = version;
        _activity = activity;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetAttribute(in TraceAttributeFieldRef name, in TraceAttributeFieldRef field)
    {
        _activity?.Attributes.Add(name, field);
    }

    public void Dispose()
    {
        _activity?.Source?.Stop(_activity, _version);
        _activity = null;
    }
}