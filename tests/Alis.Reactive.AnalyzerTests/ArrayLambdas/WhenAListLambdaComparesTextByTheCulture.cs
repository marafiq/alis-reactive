using System.Threading.Tasks;
using Alis.Reactive.Analyzers.ArrayLambdas;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.ArrayLambdas;

[TestFixture]
public sealed class WhenAListLambdaComparesTextByTheCulture
{
    [RefusedCase]
    public Task a_starts_with_by_the_culture_is_refused_at_the_call()
        => InAView("var any = doses.Any(d => {|#0:d.Ward.StartsWith(\"N\")|});", ByTheCulture(0, "d.Ward.StartsWith(\"N\")"));

    [RefusedCase]
    public Task an_ends_with_by_the_culture_in_an_inner_lambda_is_refused_at_the_call()
        => InAView("var any = doses.Any(d => d.Hours.Any(hour => {|#0:d.Ward.EndsWith(\"st\")|}));", ByTheCulture(0, "d.Ward.EndsWith(\"st\")"));

    [AcceptedCase]
    public Task the_same_test_by_ordinal_is_accepted()
        => InAView("var any = doses.Any(d => d.Ward.StartsWith(\"N\", StringComparison.Ordinal) || d.Ward.EndsWith(\"st\", StringComparison.Ordinal));");

    [AcceptedCase]
    public Task a_view_value_compared_by_the_culture_is_accepted()
        => InAView("var any = doses.Any(d => d.Units > 2 && \"North\".StartsWith(\"N\"));");

    private static Task InAView(string statements, params DiagnosticResult[] reports) => ListLambdaViews.InAView<ALIS063ListLambdaComparesTextOrdinally>(statements, reports);

    private static DiagnosticResult ByTheCulture(int at, string term)
        => ListLambdaViews.Refused(ALIS063ListLambdaComparesTextOrdinally.Id, at, $"'{term}' compares by the culture in .NET, which the browser cannot match; pass StringComparison.Ordinal, such as d.Ward.StartsWith(\"N\", StringComparison.Ordinal)");
}
