using System.Threading.Tasks;
using Alis.Reactive.Analyzers.ArrayLambdas;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.ArrayLambdas;

[TestFixture]
public sealed class WhenAListLambdaWidensAFloat
{
    [RefusedCase]
    public Task a_float_compared_with_a_double_value_is_refused_at_the_float()
        => InAView("var any = doses.Any(d => {|#0:d.Weight|} == 0.1);", Widened(0, "d.Weight"));

    [RefusedCase]
    public Task a_float_summed_by_the_double_sum_is_refused_at_the_float()
        => InAView("var total = doses.Sum(d => {|#0:d.Weight|});", Widened(0, "d.Weight"));

    [RefusedCase]
    public Task a_float_ordered_beside_a_double_member_is_refused_at_the_float()
        => InAView("var any = doses.Any(d => {|#0:d.Weight|} < d.Ratio);", Widened(0, "d.Weight"));

    [RefusedCase]
    public Task a_float_the_view_holds_beside_a_double_member_is_refused_at_the_float()
        => InAView("var pumpSetting = 7.3f; var any = doses.Any(d => d.Ratio == {|#0:pumpSetting|});", Widened(0, "pumpSetting"));

    [RefusedCase]
    public Task a_nullable_float_coalesced_with_a_double_is_refused_at_the_float()
        => InAView("var total = doses.Sum(d => {|#0:d.Flush|} ?? 0.5);", Widened(0, "d.Flush"));

    [RefusedCase]
    public Task a_float_summed_in_a_view_as_razor_writes_it_is_refused_at_the_float()
        => ListLambdaViews.InARazorView<ALIS070ListLambdaWidensNoFloat>("var total = doses.Sum(d => {|#0:d.Weight|});", Widened(0, "d.Weight"));

    [AcceptedCase]
    public Task a_float_compared_with_a_float_value_is_accepted()
        => InAView("var any = doses.Any(d => d.Weight == 0.1f);");

    [AcceptedCase]
    public Task a_nullable_float_coalesced_with_a_float_is_accepted()
        => InAView("var any = doses.Any(d => (d.Flush ?? 0f) == 0.1f);");

    [AcceptedCase]
    public Task a_float_constant_the_compiler_folds_beside_a_double_is_accepted()
        => InAView("var any = doses.Any(d => d.Ratio == 7.3f);");

    private static Task InAView(string statements, params DiagnosticResult[] reports) => ListLambdaViews.InAView<ALIS070ListLambdaWidensNoFloat>(statements, reports);

    private static DiagnosticResult Widened(int at, string term)
        => ListLambdaViews.Refused(ALIS070ListLambdaWidensNoFloat.Id, at,
            $"'{term}' is a float widened to a double, which .NET reads as the float's binary value, 0.10000000149011612 for 0.1f, and the browser as its text, 0.1; compare it with a float value, such as d => d.Weight == 0.1f, or declare it double or decimal");
}
