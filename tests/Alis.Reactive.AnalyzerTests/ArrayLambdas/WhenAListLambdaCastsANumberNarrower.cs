using System.Threading.Tasks;
using Alis.Reactive.Analyzers.ArrayLambdas;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.ArrayLambdas;

[TestFixture]
public sealed class WhenAListLambdaCastsANumberNarrower
{
    [RefusedCase]
    public Task a_fraction_cast_to_a_whole_number_is_refused_at_the_cast()
        => InAView("var any = doses.Any(d => {|#0:(int)d.Ratio|} > 2);", Narrowed(0, "(int)d.Ratio"));

    [RefusedCase]
    public Task a_long_cast_to_an_int_in_a_select_is_refused_at_the_cast()
        => InAView("var counts = doses.Select(d => {|#0:(int)d.Count|});", Narrowed(0, "(int)d.Count"));

    [RefusedCase]
    public Task a_fraction_cast_to_an_int_in_a_sum_is_refused_at_the_cast()
        => InAView("var total = doses.Sum(d => {|#0:(int)d.Ratio|});", Narrowed(0, "(int)d.Ratio"));

    [RefusedCase]
    public Task a_decimal_cast_to_an_enum_is_refused_at_the_cast()
        => InAView("var any = doses.Any(d => {|#0:(Stage)d.Price|} == Stage.Open);", Narrowed(0, "(Stage)d.Price"));

    [RefusedCase]
    public Task a_double_cast_to_a_float_is_refused_at_the_cast()
        => InAView("var any = doses.Any(d => {|#0:(float)d.Ratio|} == 7.3f);", Narrowed(0, "(float)d.Ratio"));

    [RefusedCase]
    public Task an_int_the_compiler_converts_to_a_float_is_refused_at_the_int()
        => InAView("var any = doses.Any(d => {|#0:d.Units|} == 2.5f);", Narrowed(0, "d.Units"));

    [AcceptedCase]
    public Task a_double_compared_with_a_float_value_is_accepted()
        => InAView("var any = doses.Any(d => d.Ratio == 7.3f);");

    [AcceptedCase]
    public Task the_member_itself_is_accepted()
        => InAView("var any = doses.Any(d => d.Ratio > 2);");

    [AcceptedCase]
    public Task a_widening_cast_is_accepted()
        => InAView("var any = doses.Any(d => (long)d.Units > 2 && (double)d.Units > 2.5);");

    [AcceptedCase]
    public Task a_constant_cast_narrower_is_accepted()
        => InAView("var any = doses.Any(d => d.Units > (int)2.5);");

    private static Task InAView(string statements, params DiagnosticResult[] reports) => ListLambdaViews.InAView<ALIS065ListLambdaCastsNoNumberNarrower>(statements, reports);

    private static DiagnosticResult Narrowed(int at, string term)
        => ListLambdaViews.Refused(ALIS065ListLambdaCastsNoNumberNarrower.Id, at, $"'{term}' casts a number to a narrower one, which changes the value as C# computes it and not as the browser does; compare the member itself");
}
