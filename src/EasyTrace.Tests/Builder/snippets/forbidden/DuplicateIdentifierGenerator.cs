// EXPECT: CS1929

using EasyTrace.Identifier;
using EasyTrace.Identifier.Generator;

namespace EasyTrace.Tests.Builder.snippets.forbidden;

public static class Example
{
    public static void Run()
    {
        TraceActivitySourceBuilder.Create()
            .SetIdentifierGenerator(Xoshiro256PlusPlusShared.Instance)
            .SetIdentifierGenerator(Xoshiro256PlusPlusShared.Instance);
    }
}