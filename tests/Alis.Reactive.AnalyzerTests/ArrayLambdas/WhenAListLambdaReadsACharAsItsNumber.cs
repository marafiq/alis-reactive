using System.Threading.Tasks;
using Alis.Reactive.Analyzers.ArrayLambdas;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.ArrayLambdas;

[TestFixture]
public sealed class WhenAListLambdaReadsACharAsItsNumber
{
    [RefusedCase]
    public Task a_char_member_compared_with_a_number_member_is_refused_at_the_char()
        => InAView("var any = doses.Any(d => {|#0:d.Route|} == d.Units);", ReadAsItsNumber(0, "d.Route"));

    [RefusedCase]
    public Task a_char_member_compared_with_a_long_the_view_holds_is_refused_at_the_char()
        => InAView("var any = doses.Any(d => {|#0:d.Route|} == limit);", ReadAsItsNumber(0, "d.Route"));

    [RefusedCase]
    public Task a_char_member_summed_as_a_number_is_refused_at_the_char()
        => InAView("var total = doses.Sum(d => (decimal){|#0:d.Route|});", ReadAsItsNumber(0, "d.Route"));

    [RefusedCase]
    public Task a_view_razor_compiled_that_sums_a_char_is_refused_at_the_char()
        => ListLambdaViews.InARazorView<ALIS069ListLambdaReadsACharAsAChar>("var total = doses.Sum(d => (decimal){|#0:d.Route|});", ReadAsItsNumber(0, "d.Route"));

    [AcceptedCase]
    public Task a_char_member_compared_with_a_char_is_accepted()
        => InAView("var any = doses.Any(d => d.Route == 'I' || d.Route == d.Backup);");

    [AcceptedCase]
    public Task a_char_member_compared_with_an_int_the_view_holds_is_accepted()
        => InAView("var units = 73; var any = doses.Any(d => d.Route == units);");

    private static Task InAView(string statements, params DiagnosticResult[] reports) => ListLambdaViews.InAView<ALIS069ListLambdaReadsACharAsAChar>(statements, reports);

    private static DiagnosticResult ReadAsItsNumber(int at, string term)
        => ListLambdaViews.Refused(ALIS069ListLambdaReadsACharAsAChar.Id, at, $"'{term}' is a char read as its number, and the browser holds a char as its text, with no number; compare the char itself, such as d => d.Route == 'I', or move the work to the server");
}
