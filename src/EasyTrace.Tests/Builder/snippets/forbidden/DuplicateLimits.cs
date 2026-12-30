// EXPECT: CS1929

namespace EasyTrace.Tests.Builder.snippets.forbidden;

public static class Example
{
    public static void Run()
    {
        TraceActivitySourceBuilder.Create()
            .SetLimits(new())
            .SetLimits(new());
    }
}