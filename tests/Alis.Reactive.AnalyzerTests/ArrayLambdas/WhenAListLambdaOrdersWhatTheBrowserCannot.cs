using System.Threading.Tasks;
using Alis.Reactive.Analyzers.ArrayLambdas;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.ArrayLambdas;

[TestFixture]
public sealed class WhenAListLambdaOrdersWhatTheBrowserCannot
{
    [RefusedCase]
    public Task two_enum_members_ordered_are_refused_at_the_comparison()
        => InAView("var any = doses.Any(d => {|#0:d.Stage > d.Wanted|});", Unordered(0, "d.Stage > d.Wanted"));

    [RefusedCase]
    public Task two_enum_members_ordered_in_a_filter_are_refused_at_the_comparison()
        => InAView("var kept = doses.Where(d => d.Units > 1 && {|#0:d.Stage <= d.Wanted|});", Unordered(0, "d.Stage <= d.Wanted"));

    [AcceptedCase]
    public Task two_enum_members_compared_for_equality_are_accepted()
        => InAView("var any = doses.Any(d => d.Stage == d.Wanted);");

    [AcceptedCase]
    public Task two_numbers_and_two_chars_ordered_are_accepted()
        => InAView("var any = doses.Any(d => d.Units > d.Count && d.Route < d.Backup);");

    [AcceptedCase]
    public Task an_enum_member_ordered_against_a_view_value_is_accepted()
        => InAView("var any = doses.Any(d => d.Stage > Stage.Open);");

    private static Task InAView(string statements, params DiagnosticResult[] reports) => ListLambdaViews.InAView<ALIS064ListLambdaOrdersWhatTheBrowserOrders>(statements, reports);

    private static DiagnosticResult Unordered(int at, string term)
        => ListLambdaViews.Refused(ALIS064ListLambdaOrdersWhatTheBrowserOrders.Id, at, $"'{term}' orders values the browser cannot order as .NET does; order numbers, a char, or a date or a time, or order on the server");
}
