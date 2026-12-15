using System.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using NUnit.Framework;

namespace Alis.Reactive.ArchitectureTests;

[TestFixture]
public class WhenTheTestsOfAnAssemblyAreListed
{
    private const string Lister = "scripts/list-tests.cs";
    private const string Fixture = "Care.Tests.WhenAWardOpens";

    private const string TheMarks = """
        namespace Alis.Reactive.Conformance.World
        {
            [System.AttributeUsage(System.AttributeTargets.Method)]
            public sealed class FailsForAttribute(string promise) : System.Attribute
            {
                public string Promise { get; } = promise;
            }
        }

        namespace NUnit.Framework
        {
            [System.AttributeUsage(System.AttributeTargets.Method)]
            public sealed class TestAttribute : System.Attribute;

            [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true)]
            public sealed class TestCaseAttribute : System.Attribute
            {
                public TestCaseAttribute(object? arg) => Arguments = [arg];

                public TestCaseAttribute(object? arg1, object? arg2) => Arguments = [arg1, arg2];

                public TestCaseAttribute(params object?[]? arguments) => Arguments = arguments;

                public object?[]? Arguments { get; }
            }
        }

        namespace Care.Tests
        {
            public sealed class WhenAWardOpens
            {
                [NUnit.Framework.Test]
                [Alis.Reactive.Conformance.World.FailsFor("M1.F1 X1.1 0")]
                public string the_ward_opens() => "open";

        ROWS
                public string the_ward_shows(string promise) => promise;
            }
        }
        """;

    [AcceptedCase]
    public void a_row_is_listed_as_the_test_of_its_first_argument_with_the_name_nunit_gives_it()
        => Assert.That(List(
                """[NUnit.Framework.TestCase("M1.F1 X1.2 0")]""",
                """[NUnit.Framework.TestCase("M1.F1 X1.3 0", "- paragraph: \"Bed 4\"\n- term: Ward\tA\\B")]""",
                """[NUnit.Framework.TestCase("M1.F1 X1.4 0", "/wards/east", 2, true, null)]"""),
            Is.EqualTo(string.Join("\n",
                "exit 0",
                $"M1.F1 X1.1 0\t{Fixture}\tthe_ward_opens\tWards",
                $"M1.F1 X1.2 0\t{Fixture}\tthe_ward_shows(\"M1.F1 X1.2 0\")\tWards",
                $"M1.F1 X1.3 0\t{Fixture}\tthe_ward_shows(\"M1.F1 X1.3 0\",\"- paragraph: \\\"Bed 4\\\"\\n- term: Ward\\tA\\\\B\")\tWards",
                $"M1.F1 X1.4 0\t{Fixture}\tthe_ward_shows(\"M1.F1 X1.4 0\",\"/wards/east\",2,True,null)\tWards",
                "")));

    [RefusedCase]
    public void a_row_whose_argument_the_listing_cannot_name_or_whose_first_argument_is_no_promise_is_refused()
        => Assert.That(List(
                """[NUnit.Framework.TestCase("M1.F1 X1.2 0", 2.5)]""",
                """[NUnit.Framework.TestCase(4, "M1.F1 X1.3 0")]"""),
            Is.EqualTo(string.Join("\n",
                "exit 2",
                $"[list-tests] {Fixture}.the_ward_shows: a row's first argument is no promise constant, so the row carries no promise.",
                $"[list-tests] {Fixture}.the_ward_shows: the row of 'M1.F1 X1.2 0' takes a Double as its argument 2, which this listing does not name as NUnit does; a row's arguments are strings, integers and booleans.",
                "")));

    private static string List(params string[] rows)
    {
        using var folder = new WrittenFolder();
        var source = TheMarks.Replace("ROWS", string.Join("\n", rows.Select(row => "        " + row)), StringComparison.Ordinal);
        var compilation = CSharpCompilation.Create(
            "Care.Tests",
            [CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.CSharp14), "/src/Care.Tests/Wards/WhenAWardOpens.cs", System.Text.Encoding.UTF8)],
            ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
                .Where(assembly => Path.GetDirectoryName(assembly) != Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory))
                .Select(assembly => (MetadataReference)MetadataReference.CreateFromFile(assembly)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, optimizationLevel: OptimizationLevel.Debug, nullableContextOptions: NullableContextOptions.Enable));
        using var image = new MemoryStream();
        using var symbols = new MemoryStream();
        var emitted = compilation.Emit(image, symbols, options: new EmitOptions(debugInformationFormat: DebugInformationFormat.PortablePdb, pdbFilePath: "Care.Tests.pdb"));
        if (!emitted.Success)
            throw new InvalidOperationException("The case's tests do not compile: " + string.Join("; ", emitted.Diagnostics.Where(found => found.Severity == DiagnosticSeverity.Error)));

        var assembly = folder.Write("bin/Care.Tests.dll", image.ToArray());
        folder.Write("bin/Care.Tests.pdb", symbols.ToArray());
        var start = new ProcessStartInfo("dotnet", ["run", Lister, "-p:RestorePackagesWithLockFile=false", "--", assembly])
        {
            WorkingDirectory = Repository.Root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        using var started = Process.Start(start) ?? throw new InvalidOperationException("dotnet could not be started");
        var output = started.StandardOutput.ReadToEndAsync();
        var errors = started.StandardError.ReadToEndAsync();
        started.WaitForExit();
        var refusals = errors.Result.Split('\n').Where(line => line.StartsWith("[list-tests] ", StringComparison.Ordinal)).Select(line => line + "\n");
        var read = $"exit {started.ExitCode}\n" + string.Concat(refusals) + output.Result;
        return started.ExitCode is 0 or 2 ? read : read + errors.Result;
    }
}
