using System.Threading.Tasks;
using Alis.Reactive.Analyzers.ArrayLambdas;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.ArrayLambdas;

[TestFixture]
public sealed class WhenAListLambdaCastsADecimal
{
    [RefusedCase]
    public Task a_decimal_cast_to_a_double_is_refused_at_the_member()
        => InAView("var any = doses.Any(d => (double){|#0:d.Price|} > 2.5);", CastsADecimal(0, "d.Price"));

    [RefusedCase]
    public Task a_double_cast_to_a_decimal_in_a_sum_is_refused_at_the_member()
        => InAView("var total = doses.Sum(d => (decimal){|#0:d.Ratio|});", CastsADecimal(0, "d.Ratio"));

    [RefusedCase]
    public Task the_apps_conversion_to_a_decimal_is_refused_at_the_member()
        => InAView("var any = doses.Any(d => (decimal){|#0:d.Fee.Value|} > 3m);", CastsADecimal(0, "d.Fee.Value"));

    [AcceptedCase]
    public Task a_whole_number_cast_to_a_decimal_is_accepted()
        => InAView("var any = doses.Any(d => (decimal)d.Units > 3m && (decimal)d.Count > 3m);");

    [AcceptedCase]
    public Task the_decimal_itself_is_accepted()
        => InAView("var any = doses.Any(d => d.Price > 2.5m);");

    private static Task InAView(string statements, params DiagnosticResult[] reports) => ListLambdaViews.InAView<ALIS067ListLambdaCastsNoDecimalToAFraction>(statements, reports);

    private static DiagnosticResult CastsADecimal(int at, string term)
        => ListLambdaViews.Refused(ALIS067ListLambdaCastsNoDecimalToAFraction.Id, at, $"'{term}' is cast to or from decimal, which rounds as C# computes it and not as the browser does; keep the member's own type, or move the work to the server");
}
