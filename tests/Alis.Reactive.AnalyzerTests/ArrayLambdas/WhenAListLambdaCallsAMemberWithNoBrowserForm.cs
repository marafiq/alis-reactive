using System.Threading.Tasks;
using Alis.Reactive.Analyzers.ArrayLambdas;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.ArrayLambdas;

[TestFixture]
public sealed class WhenAListLambdaCallsAMemberWithNoBrowserForm
{
    [RefusedCase]
    public Task a_call_outside_the_table_is_refused_at_the_call()
        => InAView("var any = doses.Any(d => {|#0:d.Ward.StartsWith('N')|});", NoBrowserForm(0, "d.Ward.StartsWith('N')"));

    [RefusedCase]
    public Task a_view_razor_compiled_that_calls_outside_the_table_is_refused_at_the_call()
        => ListLambdaViews.InARazorView<ALIS062ListLambdaCallsATranslatedMember>("var any = doses.Any(d => {|#0:d.Ward.StartsWith('N')|});", NoBrowserForm(0, "d.Ward.StartsWith('N')"));

    [RefusedCase]
    public Task a_call_in_an_inner_lambda_is_refused_at_the_call()
        => InAView("var any = doses.Any(d => d.Hours.Any(hour => {|#0:hour.ToString()|} == \"8\"));", NoBrowserForm(0, "hour.ToString()"));

    [RefusedCase]
    public Task a_read_through_an_indexer_is_refused_at_the_read()
        => InAView("var any = doses.Any(d => {|#0:d.Hours[0]|} == 8);", NoBrowserForm(0, "d.Hours[0]"));

    [RefusedCase]
    public Task a_member_read_past_an_indexer_is_refused_at_the_member()
        => InAView("var any = doses.Any(d => {|#0:d.Seals[0].Tag|} == \"S4\");", NoBrowserForm(0, "d.Seals[0].Tag"));

    [RefusedCase]
    public Task a_sum_of_arithmetic_is_refused_at_the_arithmetic()
        => InAView("var total = doses.Sum(d => {|#0:d.Units * 2|});", NoBrowserForm(0, "d.Units * 2"));

    [RefusedCase]
    public Task a_key_that_calls_outside_the_table_is_refused_at_the_call()
        => InAView("var sorted = doses.OrderBy(d => {|#0:d.Ward.IndexOf('x')|});", NoBrowserForm(0, "d.Ward.IndexOf('x')"));

    [AcceptedCase]
    public Task the_same_test_by_a_translated_call_is_accepted()
        => InAView("var any = doses.Any(d => d.Ward.StartsWith(\"N\", StringComparison.Ordinal));");

    [AcceptedCase]
    public Task members_the_framework_translates_are_accepted()
        => InAView("var any = doses.Any(d => d.Ward.Trim().ToUpperInvariant().Contains(\"N\") && d.Hours.Count(hour => hour > 8) > 1 && d.Ward.Length > 2 && !string.IsNullOrEmpty(d.Ward) && d.Hours.Count > 0);");

    [AcceptedCase]
    public Task a_lookup_in_a_list_the_view_holds_is_accepted()
        => InAView("var units = new[] { 1, 2 }; var wards = new List<string> { \"N\" }; var any = doses.Any(d => units.Contains(d.Units) && wards.Contains(d.Ward));");

    [AcceptedCase]
    public Task a_call_that_reads_no_item_is_accepted()
        => InAView("var any = doses.Any(d => d.Ward == limit.ToString());");

    [AcceptedCase]
    public Task a_lambda_a_variable_holds_is_accepted()
        => InAView("var any = doses.Any(held);");

    [AcceptedCase]
    public Task a_project_that_references_no_core_is_accepted()
        => new Case<ALIS062ListLambdaCallsATranslatedMember>()
            .WithFile("Rounds/Doses.cs", "namespace TestProject.Rounds; public static class Doses { public static bool Any(string ward) => System.Linq.Enumerable.Any(new[] { ward }, held => held.StartsWith('N')); }")
            .WithoutTheCore()
            .RunAsync();

    private static Task InAView(string statements, params DiagnosticResult[] reports) => ListLambdaViews.InAView<ALIS062ListLambdaCallsATranslatedMember>(statements, reports);

    private static DiagnosticResult NoBrowserForm(int at, string term)
        => ListLambdaViews.Refused(ALIS062ListLambdaCallsATranslatedMember.Id, at, $"'{term}' has no browser form in a list's lambda; use a member the framework translates, or move the work to the server");
}
