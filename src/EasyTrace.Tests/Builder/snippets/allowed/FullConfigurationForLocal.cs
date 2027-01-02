using EasyTrace;
using EasyTrace.Identifier.Generator;
using EasyTrace.Time;

namespace EasyTrace.Tests.Builder.snippets.allowed;

public static class Example
{
    public static void Run()
    {
        var builder = TraceActivitySourceBuilder.Create()
            .SetLimits(new())
            .SetClockProvider(new SystemClockProvider())
            .SetIdentifierGenerator(Xoshiro256PlusPlusShared.Instance)
            .SetBatchExportOptions(new())
            .SetResources([new("k", "v")])
            .AddResources([new("k2", "v2")])
            .AddExporter(new DummyExporter())
            .AddInterceptor(new DummyInterceptor())
            .SetContextMode(ContextMode.Local);

        var built = builder.Build("source1", out TraceActivitySourceLocal source1);
        TraceActivitySourceLocal source2 = built.Build("source2");
    }
}