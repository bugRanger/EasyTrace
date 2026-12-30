using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace EasyTrace.Tests.Builder;

[TestFixture]
public class TraceActivitySourceBuilderCompileTests
{
    private static readonly string SnippetsRoot = Path.Combine(AppContext.BaseDirectory, "Builder", "snippets");

    private static readonly Regex ExpectRegex = new(
        @"//\s*EXPECT:\s*(?<codes>[A-Z0-9,\t]+)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static IEnumerable<TestCaseData> AllowedFiles =>
        Directory.GetFiles(Path.Combine(SnippetsRoot, "allowed"), "*.cs")
            .Select(path => new TestCaseData(path).SetName($"Allowed_{Path.GetFileNameWithoutExtension(path)}"));

    public static IEnumerable<TestCaseData> ForbiddenFiles =>
        Directory.GetFiles(Path.Combine(SnippetsRoot, "forbidden"), "*.cs")
            .Select(path => new TestCaseData(path).SetName($"Forbidden_{Path.GetFileNameWithoutExtension(path)}"));

    [TestCaseSource(nameof(AllowedFiles))]
    public void AllowedSnippet_ShouldCompileWithoutErrors(string filePath)
    {
        var errors = CompileFile(filePath);
        Assert.That(errors, Is.Empty, () => $"{Path.GetFileName(filePath)} failed:\n{FormatErrors(errors)}");
    }

    [TestCaseSource(nameof(ForbiddenFiles))]
    public void ForbiddenSnippet_ShouldFailWithExpectedDiagnosticCodes(string filePath)
    {
        var fileName = Path.GetFileName(filePath);
        var sourceCode = File.ReadAllText(filePath);
        var expectedCodes = ParseExpectedCodes(sourceCode);

        Assert.That(
            expectedCodes,
            Is.Not.Empty,
            $"В файле {fileName} не указан ожидаемый код ошибки. Добавьте комментарий вида '// EXPECT: CS1061'.");

        var errors = CompileFile(filePath, sourceCode);
        var actualCodes = errors.Select(e => e.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);

        // 1. Проверяем, что все ожидаемые ошибки возникли
        foreach (var expected in expectedCodes)
        {
            Assert.That(
                actualCodes,
                Does.Contain(expected),
                () => $"{fileName}: ожидалась ошибка {expected}, но получены:\n{FormatErrors(errors)}");
        }

        // 2. Проверяем, что нет случайных ошибок (например, сломанных using или имен типов)
        var unexpectedErrors = errors
            .Where(e => !expectedCodes.Contains(e.Id))
            .ToList();

        Assert.That(
            unexpectedErrors,
            Is.Empty,
            () => $"{fileName}: обнаружены неожиданные ошибки компиляции:\n{FormatErrors(unexpectedErrors)}");
    }

    private static HashSet<string> ParseExpectedCodes(string sourceCode)
    {
        var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (Match match in ExpectRegex.Matches(sourceCode))
        {
            var rawCodes = match.Groups["codes"].Value
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var code in rawCodes)
            {
                result.Add(code);
            }
        }

        return result;
    }

    private static List<Diagnostic> CompileFile(string filePath, string? sourceCode = null)
    {
        var sharedDoublesPath = Path.Combine(SnippetsRoot, "TestData.cs");
        sourceCode ??= File.ReadAllText(filePath);

        var trees = new[]
        {
            CSharpSyntaxTree.ParseText(File.ReadAllText(sharedDoublesPath), path: sharedDoublesPath),
            CSharpSyntaxTree.ParseText(sourceCode, path: filePath),
        };

        var references = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => !a.IsDynamic && !string.IsNullOrWhiteSpace(a.Location))
            .Select(a => MetadataReference.CreateFromFile(a.Location))
            .Append(MetadataReference.CreateFromFile(typeof(TraceActivitySourceBuilder).Assembly.Location))
            .DistinctBy(r => r.Display)
            .ToList();

        var compilation = CSharpCompilation.Create(
            assemblyName: $"TypeStateTest_{Guid.NewGuid():N}",
            syntaxTrees: trees,
            references: references,
            options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        return compilation.GetDiagnostics()
            .Where(d => d.Severity == DiagnosticSeverity.Error)
            .ToList();
    }

    private static string FormatErrors(IEnumerable<Diagnostic> diagnostics) =>
        string.Join(Environment.NewLine, diagnostics.Select(d => $"  [{d.Id}] {d.GetMessage()}"));
}
