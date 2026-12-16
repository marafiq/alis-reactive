using System.Threading.Tasks;
using Alis.Reactive.Analyzers.ArrayLambdas;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.ArrayLambdas;

[TestFixture]
public sealed class WhenAListLambdaCoalescesByAnAppsConversion
{
    [RefusedCase]
    public Task a_coalesce_that_converts_its_left_side_is_refused_at_the_coalesce()
        => InAView("var any = doses.Any(d => ({|#0:d.Fee ?? 0m|}) > 3m);", Coalesced(0, "d.Fee ?? 0m"));

    [RefusedCase]
    public Task a_coalesce_that_converts_its_left_side_in_a_sum_is_refused_at_the_coalesce()
        => InAView("var total = doses.Sum(d => {|#0:d.Fee ?? 0m|});", Coalesced(0, "d.Fee ?? 0m"));

    [AcceptedCase]
    public Task a_coalesce_of_one_type_is_accepted()
        => InAView("var any = doses.Any(d => (d.Cost ?? 0m) > 3m);");

    private static Task InAView(string statements, params DiagnosticResult[] reports) => ListLambdaViews.InAView<ALIS068ListLambdaCoalescesValuesOfOneType>(statements, reports);

    private static DiagnosticResult Coalesced(int at, string term)
        => ListLambdaViews.Refused(ALIS068ListLambdaCoalescesValuesOfOneType.Id, at, $"'{term}' converts its left side by a user-defined conversion, which the browser does not have; coalesce values of one type, or move the work to the server");
}
