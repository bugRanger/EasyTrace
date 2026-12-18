using System.Diagnostics;
using EasyTrace.Attribute;
using EasyTrace.Identifier;

namespace EasyTrace.Activity;

public interface ITraceActivity
{
    TraceIdentifier TraceId { get; }
    TraceIdentifier SpanId { get; }
    TraceIdentifier ParentId { get; }
    TraceActivitySource Source { get; }
    string OperationName { get; }
    ActivityKind Kind { get; }
    DateTime StartTime { get; }
    DateTime EndTime { get; }
    TimeSpan DriftTime { get; }
    TimeSpan Duration { get; }
    bool Recorded { get; }
    bool RemoteParent { get; }
    TraceAttributeList Attributes { get; }
}