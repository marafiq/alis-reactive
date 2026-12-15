using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.TestRules.AnalyzerTests;

[TestFixture]
public sealed class WhenATestCarriesItsPromise
{
    private const string TheWorldContract = "Alis.Reactive.Conformance.World.dll";
    private const string RoundsRows = "Vendors/Bench/mutants.jsonl";
    private const string Started = """{"id":"rounds-1","test":"Rounds.a_round_starts","file":"src/rounds.ts","replace":"open","with":"shut"}""";
    private const string Held = """{"id":"rounds-2","test":"Rounds.a_round_holds","file":"src/rounds.ts","replace":"hold","with":"drop"}""";
    private const string Ended = """{"id":"rounds-3","test":"Rounds.a_round_ends","file":"src/rounds.ts","replace":"end","with":"stay"}""";
    private const string Unknown = """{"id":"rounds-4","test":"Rounds.no_such_promise","file":"src/rounds.ts","replace":"end","with":"stay"}""";
    private const string Escaped = """{ "id" : "rounds-5", "test" : "Rounds.a_round_starts", "replace" : "say \"hi\"\n\t\\\/", "with" : "\u0041" }""";

    private const string AWorld = "using Alis.Reactive.Conformance.World;\n\n"
                                  + "namespace Alis.Reactive.Conformance.World\n{\n"
                                  + "    [AttributeUsage(AttributeTargets.Method)] public sealed class FailsForAttribute(string promise) : Attribute { public string Promise { get; } = promise; }\n"
                                  + "    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)] public sealed class HoldsAttribute(object gate) : Attribute { public object Gate { get; } = gate; }\n"
                                  + "    public enum RoundGate { Start, Finish }\n"
                                  + "    public static class Harness { public static void Arm(RoundGate gate) { } }\n"
                                  + "    public static class Promises\n    {\n"
                                  + "        public static class Rounds\n        {\n"
                                  + "            public const string a_round_starts = \"rounds start\";\n"
                                  + "            [Holds(RoundGate.Start)]\n"
                                  + "            public const string a_round_holds = \"rounds hold\";\n"
                                  + "            public const string a_round_ends = \"rounds end\";\n"
                                  + "        }\n    }\n}\n\n";

    private static Case<TEST012TestCarriesItsPromise> AProject(string tests)
        => new Case<TEST012TestCarriesItsPromise>().Without(TheWorldContract).WithFile("WhenARoundStarts.cs", AWorld + tests);

    [AcceptedCase]
    public Task a_test_that_carries_a_promise_constant_in_a_fixture_named_for_its_situation_is_accepted()
        => AProject(
                "public sealed class WhenARoundStarts\n{\n    [Test]\n    [FailsFor(Promises.Rounds.a_round_starts)]\n    public void the_round_is_listed() { }\n\n"
                + "    [FailsFor(Promises.Rounds.a_round_starts)]\n    private static void Listed() { }\n}\n"
                + "internal static class Rounds { internal static void Start() { } }\n")
            .RunAsync();

    [RefusedCase]
    public Task a_test_with_no_mark_is_refused_at_its_name()
        => AProject("public sealed class WhenARoundStarts\n{\n    [Test]\n    public void {|#0:the_round_is_listed|}() { }\n}\n")
            .Expecting(Report(0, "'the_round_is_listed' carries no [FailsFor]; a test names the one promise it proves"))
            .RunAsync();

    [RefusedCase]
    public Task a_promise_named_by_a_text_or_a_constant_of_the_tests_own_is_refused_at_the_value()
        => AProject(
                "public sealed class WhenARoundStarts\n{\n    private const string Mine = \"rounds start\";\n\n"
                + "    [Test]\n    [FailsFor({|#0:\"rounds start\"|})]\n    public void the_round_is_listed() { }\n\n"
                + "    [Test]\n    [FailsFor({|#1:Mine|})]\n    public void the_round_is_open() { }\n\n"
                + "    [TestCase({|#2:\"rounds end\"|}, \"Ada\")]\n    [TestCase({|#3:Mine|})]\n    [TestCase({|#4:null|})]\n"
                + "    [TestCase({|#5:\"rounds held\"|}, \"Ada\", \"North\", 3)]\n    public void the_round_is_named(string promise, string nurse = \"\", string ward = \"\", int beds = 0) { }\n}\n")
            .Expecting(
                NamedByItsOwn(0, "the_round_is_listed"),
                NamedByItsOwn(1, "the_round_is_open"),
                NamedByItsOwn(2, "the_round_is_named"),
                NamedByItsOwn(3, "the_round_is_named"),
                NamedByItsOwn(4, "the_round_is_named"),
                NamedByItsOwn(5, "the_round_is_named"))
            .RunAsync();

    [AcceptedCase]
    public Task rows_that_each_name_a_promise_constant_first_are_accepted()
        => AProject(
                "public sealed class WhenARoundStarts\n{\n"
                + "    [TestCase(Promises.Rounds.a_round_starts, \"Ada\", \"North\", 3)]\n"
                + "    [TestCase(Promises.Rounds.a_round_holds, \"Ben\", \"South\", 4)]\n"
                + "    public void the_round_is_named(string promise, string nurse, string ward, int beds) => Harness.Arm(RoundGate.Start);\n\n"
                + "    [TestCase(Promises.Rounds.a_round_ends)]\n"
                + "    public void the_round_ends(string promise) { }\n}\n")
            .RunAsync();

    [RefusedCase]
    public Task a_row_that_names_no_promise_is_refused_at_the_row()
        => AProject(
                "public sealed class WhenARoundStarts\n{\n    [{|#0:TestCase|}]\n    [{|#1:TestCase()|}]\n    [{|#2:TestCase(new object[0])|}]\n"
                + "    public void the_round_is_listed() { }\n}\n")
            .Expecting(NamesNone(0), NamesNone(1), NamesNone(2))
            .RunAsync();

    [RefusedCase]
    public Task a_fails_for_beside_rows_is_refused_at_the_mark()
        => AProject(
                "public sealed class WhenARoundStarts\n{\n    [{|#0:FailsFor(Promises.Rounds.a_round_starts)|}]\n    [TestCase(Promises.Rounds.a_round_ends)]\n"
                + "    public void the_round_is_listed(string promise) { }\n}\n")
            .Expecting(Report(0, "'the_round_is_listed' carries [FailsFor] beside [TestCase] rows; each row names its promise by its first argument, so remove [FailsFor]"))
            .RunAsync();

    [RefusedCase]
    public Task a_fixture_not_named_when_and_its_situation_is_refused_at_its_name()
        => AProject(
                "public sealed class {|#0:RoundTests|}\n{\n    [Test]\n    [FailsFor(Promises.Rounds.a_round_starts)]\n    public void the_round_is_listed() { }\n}\n"
                + "public sealed class {|#1:Whenever|}\n{\n    [Test]\n    [FailsFor(Promises.Rounds.a_round_holds)]\n    public void the_round_holds() => Harness.Arm(RoundGate.Start);\n}\n"
                + "public sealed class {|#2:RoundRows|}\n{\n    [TestCase(Promises.Rounds.a_round_ends)]\n    public void the_round_ends(string promise) { }\n}\n")
            .Expecting(
                Report(0, "'RoundTests' holds a test and is not named When and its situation; name the fixture for the situation its tests share"),
                Report(1, "'Whenever' holds a test and is not named When and its situation; name the fixture for the situation its tests share"),
                Report(2, "'RoundRows' holds a test and is not named When and its situation; name the fixture for the situation its tests share"))
            .RunAsync();

    [RefusedCase]
    public Task a_test_or_a_row_that_never_arms_the_gate_its_promise_holds_is_refused_at_its_name()
        => AProject(
                "public sealed class WhenARoundHolds\n{\n    [Test]\n    [FailsFor(Promises.Rounds.a_round_holds)]\n"
                + "    public void {|#0:the_round_holds|}() => Harness.Arm(RoundGate.Finish);\n}\n"
                + "public sealed class WhenARoundIsHeld\n{\n    [TestCase(Promises.Rounds.a_round_ends)]\n    [TestCase(Promises.Rounds.a_round_starts)]\n"
                + "    public void the_round_is_held(string promise) => Harness.Arm(RoundGate.Finish);\n}\n")
            .Expecting(
                Report(0, "'the_round_holds' never arms RoundGate.Start, which its promise holds; arm the gate before the gesture and release it once it is held"))
            .RunAsync();

    [RefusedCase]
    public Task a_row_whose_promise_holds_a_gate_the_test_never_arms_is_refused_at_its_name()
        => AProject(
                "public sealed class WhenARoundIsHeld\n{\n    [TestCase(Promises.Rounds.a_round_ends)]\n    [TestCase(Promises.Rounds.a_round_holds)]\n"
                + "    public void {|#0:the_round_is_held|}(string promise) => Harness.Arm(RoundGate.Finish);\n}\n")
            .Expecting(
                Report(0, "'the_round_is_held' never arms RoundGate.Start, which its promise holds; arm the gate before the gesture and release it once it is held"))
            .RunAsync();

    [AcceptedCase]
    public Task a_test_that_arms_the_gate_its_promise_holds_inside_a_lambda_is_accepted()
        => AProject(
                "public sealed class WhenARoundHolds\n{\n    [Test]\n    [FailsFor(Promises.Rounds.a_round_holds)]\n    public void the_round_holds()\n    {\n"
                + "        Action arm = () => Harness.Arm(RoundGate.Start);\n        arm();\n    }\n}\n")
            .RunAsync();

    [RefusedCase]
    public Task a_promise_two_tests_or_two_rows_take_is_refused_at_the_later_ones_mark()
        => AProject(
                "public sealed class WhenARoundStarts\n{\n    [Test]\n    [FailsFor(Promises.Rounds.a_round_starts)]\n    public void the_round_is_listed() { }\n\n"
                + "    [Test]\n    [{|#0:FailsFor(Promises.Rounds.a_round_starts)|}]\n    public void the_round_is_open() { }\n\n"
                + "    [{|#1:TestCase(Promises.Rounds.a_round_starts, \"Ada\")|}]\n    [TestCase(Promises.Rounds.a_round_ends, \"Ada\")]\n    [{|#2:TestCase(Promises.Rounds.a_round_ends, \"Ben\")|}]\n"
                + "    public void the_round_is_named(string promise, string nurse) { }\n}\n")
            .Expecting(
                Report(0, "'the_round_is_open' proves Promises.Rounds.a_round_starts, which 'the_round_is_listed' proves already; a promise has one test or one row"),
                Report(1, "'the_round_is_named' proves Promises.Rounds.a_round_starts, which 'the_round_is_listed' proves already; a promise has one test or one row"),
                Report(2, "'the_round_is_named' proves Promises.Rounds.a_round_ends, which 'the_round_is_named' proves already; a promise has one test or one row"))
            .RunAsync();

    [AcceptedCase]
    public Task a_mutant_row_that_names_a_promise_a_test_or_a_row_carries_is_accepted()
        => AProject(
                "public sealed class WhenARoundStarts\n{\n    [Test]\n    [FailsFor(Promises.Rounds.a_round_starts)]\n    public void the_round_is_listed() { }\n\n"
                + "    [TestCase(Promises.Rounds.a_round_ends)]\n    public void the_round_ends(string promise) { }\n}\n")
            .WithAdditionalFile(RoundsRows, Started + "\n\n" + Ended + "\n" + Escaped + "\n")
            .WithAdditionalFile("Native/mutants.jsonl", Started + "\n")
            .WithAdditionalFile("Mutants/Rounds.jsonl", "no row\n")
            .WithAdditionalFile("Vendors/Bench/mutants.md", "no row\n")
            .RunAsync();

    [RefusedCase]
    public Task a_mutant_row_that_names_a_promise_no_test_carries_is_refused_at_its_line()
        => AProject("public sealed class WhenARoundStarts\n{\n    [Test]\n    [FailsFor(Promises.Rounds.a_round_starts)]\n    public void the_round_is_listed() { }\n}\n")
            .WithAdditionalFile(RoundsRows, Started + "\n" + Held + "\n" + Unknown + "\n")
            .Expecting(
                AtRow(2, Held, "Mutant 'rounds-2' names Promises.Rounds.a_round_holds, which no test carries; every mutant has a test that catches it"),
                AtRow(3, Unknown, "Mutant 'rounds-4' names Promises.Rounds.no_such_promise, which no test carries; every mutant has a test that catches it"))
            .RunAsync();

    [RefusedCase]
    public Task a_line_that_is_no_mutant_row_is_refused_at_the_line()
    {
        string[] lines =
        [
            "rounds-6 Rounds.a_round_starts",
            """{"id":"rounds-7","file":"src/rounds.ts"}""",
            """{"id":"rounds-8","test":7}""",
            """{"id":"rounds-9","test":"Rounds.a_round_starts"} {}""",
            """{"id":"rounds-10","test":"Rounds.a_round_starts","id":"rounds-11"}""",
            """{"id":"rounds-12","test":"Rounds.a_round_starts","with":"\q"}""",
            """{"test":"Rounds.a_round_starts"}""",
        ];
        const string NoRow = "This line of mutants.jsonl is no mutant row; a row is one JSON object of texts that holds its id and its test";
        return AProject("public sealed class WhenARoundStarts\n{\n    [Test]\n    [FailsFor(Promises.Rounds.a_round_starts)]\n    public void the_round_is_listed() { }\n}\n")
            .WithAdditionalFile(RoundsRows, Escaped + "\n" + string.Join("\n", lines) + "\n")
            .Expecting(
                AtRow(2, lines[0], NoRow),
                AtRow(3, lines[1], NoRow),
                AtRow(4, lines[2], NoRow),
                AtRow(5, lines[3], NoRow),
                AtRow(6, lines[4], NoRow),
                AtRow(7, lines[5], NoRow),
                AtRow(8, lines[6], NoRow))
            .RunAsync();
    }

    [AcceptedCase]
    public Task a_project_with_no_world_contract_is_not_read()
        => new Case<TEST012TestCarriesItsPromise>()
            .Without(TheWorldContract)
            .WithFile("RoundTests.cs", "public sealed class RoundTests\n{\n    [Test]\n    public void the_round_is_listed() { }\n}\n")
            .WithAdditionalFile(RoundsRows, "no row\n")
            .RunAsync();

    [AcceptedCase]
    public Task source_that_does_not_compile_is_left_to_the_compiler()
        => AProject(
                "public sealed class WhenARoundStarts\n{\n    [Test]\n    [FailsFor(Promises.Rounds.{|CS0117:no_such_promise|})]\n    public void the_round_is_listed() { }\n\n"
                + "    [Test]\n    [FailsFor({|CS0103:missing|})]\n    public void the_round_is_open() { }\n\n"
                + "    [Test]\n    [FailsFor({|CS1503:7|})]\n    public void the_round_is_closed() { }\n\n"
                + "    [TestCase(Promises.Rounds.{|CS0117:no_such_row|})]\n    [TestCase({|CS0103:missing_row|}, \"Ada\")]\n    public void the_round_is_named(string promise, string nurse = \"\") { }\n}\n")
            .RunAsync();

    private static DiagnosticResult Report(int at, string message)
        => new DiagnosticResult(TEST012TestCarriesItsPromise.Id, DiagnosticSeverity.Error).WithLocation(at).WithMessage(message);

    private static DiagnosticResult NamedByItsOwn(int at, string test)
        => Report(at, $"'{test}' names its promise by a value of its own; [FailsFor] and a [TestCase] row's first argument take a constant of Promises, which the spec generates");

    private static DiagnosticResult NamesNone(int at)
        => Report(at, "'the_round_is_listed' has a [TestCase] row that names no promise; a row's first argument is the constant of Promises it proves");

    private static DiagnosticResult AtRow(int line, string written, string message)
        => new DiagnosticResult(TEST012TestCarriesItsPromise.Id, DiagnosticSeverity.Error)
            .WithSpan("/" + Case<TEST012TestCarriesItsPromise>.Project + "/" + RoundsRows, line, 1, line, written.Length + 1)
            .WithMessage(message);
}
