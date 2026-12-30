// EXPECT: CS1929

using EasyTrace.Time;

namespace EasyTrace.Tests.Builder.snippets.forbidden;

public static class Example
{
    public static void Run()
    {
        TraceActivitySourceBuilder.Create()
            .SetClockProvider(new SystemClockProvider())
            .SetClockProvider(new SystemClockProvider());
    }
}