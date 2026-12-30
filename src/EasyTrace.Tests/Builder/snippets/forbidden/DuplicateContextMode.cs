// EXPECT: CS1929

namespace EasyTrace.Tests.Builder.snippets.forbidden;

public static class Example
{
    public static void Run()
    {
        TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetContextMode(ContextMode.Local);
    }
}