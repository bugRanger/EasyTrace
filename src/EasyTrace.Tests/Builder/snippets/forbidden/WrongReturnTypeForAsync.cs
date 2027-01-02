// EXPECT: CS0029

using EasyTrace;

namespace EasyTrace.Tests.Builder.snippets.forbidden;

public static class Example
{
    public static void Run()
    {
        TraceActivitySourceLocal wrong = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Async)
            .Build("S");
    }
}