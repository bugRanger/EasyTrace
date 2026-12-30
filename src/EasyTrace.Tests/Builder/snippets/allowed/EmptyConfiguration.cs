using EasyTrace;
using EasyTrace.Identifier.Generator;
using EasyTrace.Time;

namespace EasyTrace.Tests.Builder.snippets.allowed;

public static class Example
{
    public static void Run()
    {
        var builder = TraceActivitySourceBuilder.Create();

        var built = builder.Build("source1", out TraceActivitySource source1);
        TraceActivitySource source2 = built.Build("source2");
    }
}