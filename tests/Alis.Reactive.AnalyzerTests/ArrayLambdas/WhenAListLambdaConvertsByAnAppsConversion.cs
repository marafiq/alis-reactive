using System.Threading.Tasks;
using Alis.Reactive.Analyzers.ArrayLambdas;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.ArrayLambdas;

[TestFixture]
public sealed class WhenAListLambdaConvertsByAnAppsConversion
{
    [RefusedCase]
    public Task a_member_cast_by_the_apps_conversion_is_refused_at_the_member()
        => InAView("var any = doses.Any(d => (string){|#0:d.Seal|} == \"S4\");", Converted(0, "d.Seal"));

    [RefusedCase]
    public Task a_member_the_apps_conversion_converts_unwritten_is_refused_at_the_member()
        => InAView("var any = doses.Any(d => {|#0:d.Seal|} == \"S4\");", Converted(0, "d.Seal"));

    [AcceptedCase]
    public Task a_member_the_converted_class_holds_is_accepted()
        => InAView("var any = doses.Any(d => d.Seal.Tag == \"S4\");");

    [AcceptedCase]
    public Task a_value_converted_before_the_lambda_is_accepted()
        => InAView("var tag = (string)new Seal(); var any = doses.Any(d => d.Ward == tag);");

    private static Task InAView(string statements, params DiagnosticResult[] reports) => ListLambdaViews.InAView<ALIS066ListLambdaConvertsByNoAppsConversion>(statements, reports);

    private static DiagnosticResult Converted(int at, string term)
        => ListLambdaViews.Refused(ALIS066ListLambdaConvertsByNoAppsConversion.Id, at, $"'{term}' is converted by a user-defined conversion, which the browser does not have; compare a member it reads, such as d => d.Seal.Tag == \"S4\", or move the work to the server");
}
