using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Alis.Reactive.Analyzers.ArrayLambdas;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.ArrayLambdas;

[TestFixture]
public sealed class WhenAListLambdaCallsAMemberTheCoreTranslates
{
    private static readonly Dictionary<string, TranslatedMember> Rows = TheCoresTables.TranslatedMembers().ToDictionary(row => row.Key, StringComparer.Ordinal);

    private static readonly string[] TranslationsThisTestReads = ["Unary", "Binary", "Ordinal", "ByTheCulture", "Lookup", "DatePart", "OffsetPart", "Matched", "Written"];

    private static readonly string[] TheViewsOwn = ["System.Collections.Generic", "Alis.Reactive.ArrayLambdas", "Alis.Reactive.ValuesAndSources"];

    private static IEnumerable<TestCaseData> EachRow => Rows.Keys.Select(key => new TestCaseData(key).SetArgDisplayNames(key));

    [Test]
    public void every_row_of_the_cores_table_translates_by_a_builder_this_test_reads()
        => Assert.That(Rows.Values.Select(row => row.Translation), Is.Not.Empty.And.All.AnyOf(TranslationsThisTestReads));

    [TestCaseSource(nameof(EachRow))]
    public Task the_member_has_a_browser_form_unless_the_core_refuses_the_characters_it_passes(string key)
        => InAView<ALIS062ListLambdaCallsATranslatedMember>(Rows[key], NoBrowserForm(Rows[key]));

    [TestCaseSource(nameof(EachRow))]
    public Task the_member_compares_by_the_culture_only_where_the_core_refuses_it(string key)
        => InAView<ALIS063ListLambdaComparesTextOrdinally>(Rows[key], ByTheCulture(Rows[key]));

    private static bool PassesCharacters(TranslatedMember row) => row is { Translation: "Unary", Operands: > 1 };

    private static string Written(TranslatedMember row) => PassesCharacters(row) ? row.PassedAsAnArray : row.Body;

    private static DiagnosticResult[] NoBrowserForm(TranslatedMember row)
        => PassesCharacters(row)
            ? [ListLambdaViews.Refused(ALIS062ListLambdaCallsATranslatedMember.Id, 0, $"'{Written(row)}' has no browser form in a list's lambda; use a member the framework translates, or move the work to the server")]
            : [];

    private static DiagnosticResult[] ByTheCulture(TranslatedMember row)
        => row.Translation == "ByTheCulture"
            ? [ListLambdaViews.Refused(ALIS063ListLambdaComparesTextOrdinally.Id, 0, $"'{row.Body}' compares by the culture in .NET, which the browser cannot match; pass StringComparison.Ordinal, such as d.Ward.StartsWith(\"N\", StringComparison.Ordinal)")]
            : [];

    private static Task InAView<TAnalyzer>(TranslatedMember row, DiagnosticResult[] reports)
        where TAnalyzer : DiagnosticAnalyzer, new()
        => new Case<TAnalyzer>()
            .WithFile("Rounds/Members.cs",
                $$"""
                {{string.Join("\n", row.Namespaces.Concat(TheViewsOwn).Distinct(StringComparer.Ordinal).Select(used => "using " + used + ";"))}}

                namespace TestProject.Rounds;

                public static class Members
                {
                    public static void Read(TypedSource<IReadOnlyList<{{row.Item}}>> items)
                    {
                        var read = items.Select(({{row.Item}} {{row.Parameter}}) => {|#0:{{Written(row)}}|});
                    }
                }
                """)
            .Expecting(reports)
            .RunAsync();
}
