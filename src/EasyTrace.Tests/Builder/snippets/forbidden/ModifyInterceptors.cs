// EXPECT: CS1929

namespace EasyTrace.Tests.Builder.snippets.forbidden;

public static class Example
{
    public static void Run()
    {
        var builder = TraceActivitySourceBuilder.Create().Build("S", out _);
        builder.AddInterceptor(new DummyInterceptor());
    }
}