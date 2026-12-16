using System.Threading.Tasks;
using Alis.Reactive.Analyzers.RequestsAndResponses;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.RequestsAndResponses;

[TestFixture]
public sealed class WhenAPlaceholderIsFilledByADate
{
    [RefusedCase]
    public Task a_date_filling_a_placeholder_is_refused_at_its_member_lambda()
        => Sends("query.Path({|#0:r => r.On|}, new DateTime(2026, 11, 15));", ADate(0, "r => r.On", "On"));

    [RefusedCase]
    public Task a_nullable_date_a_source_fills_is_refused()
        => Sends("queried.Path({|#0:r => r.Until|}, day);", ADate(0, "r => r.Until", "Until"));

    [RefusedCase]
    public Task an_instant_in_a_body_requests_placeholder_is_refused()
        => Sends("body.Path({|#0:r => r.Since|}, instant);", ADate(0, "r => r.Since", "Since"));

    [RefusedCase]
    public Task a_nullable_instant_is_refused_in_each_parts_door()
        => Sends("bodied.Path({|#0:r => r.Seen|}, instant); whole.Path({|#1:r => r.Seen|}, instant);", ADate(0, "r => r.Seen", "Seen"), ADate(1, "r => r.Seen", "Seen"));

    [RefusedCase]
    public Task a_date_in_a_view_as_razor_writes_it_is_refused()
        => Sends("query.Path({|#0:request => request.On|}, new DateTime(2026, 11, 15));", "Microsoft.CodeAnalysis.Razor.Compiler/Microsoft.NET.Sdk.Razor.SourceGenerators.RazorSourceGenerator/Rota_cshtml.g.cs", ADate(0, "request => request.On", "On"));

    [AcceptedCase]
    public Task a_number_a_text_and_a_time_of_day_filling_placeholders_are_accepted()
        => Sends("query.Path(r => r.Ward, 4).Path(r => r.Name, \"North\").Path(r => r.Starts, TimeSpan.FromHours(7));");

    [AcceptedCase]
    public Task a_date_sent_in_the_query_is_accepted()
        => Sends("query.Query(r => r.On, new DateTime(2026, 11, 15));");

    [AcceptedCase]
    public Task a_nested_date_is_left_to_the_render_which_refuses_it_as_no_top_level_placeholder()
        => Sends("query.Path(r => r.Stay.On, new DateTime(2026, 11, 15));");

    [AcceptedCase]
    public Task a_lambda_that_reads_past_its_parameter_is_left_to_the_render()
        => Sends("query.Path(r => other.On, new DateTime(2026, 11, 15));");

    [AcceptedCase]
    public Task a_project_that_references_no_core_is_accepted()
        => new Case<ALIS047PlaceholderTakesNoDate>()
            .WithFile("Rota/Rota.cs", "using System; public sealed class Parts<T> { public Parts<T> Path<TValue>(System.Linq.Expressions.Expression<Func<T, TValue>> member, TValue value) => this; } public sealed class Day { public DateTime On { get; set; } } public static class Rota { public static void Send(Parts<Day> parts) => parts.Path(r => r.On, DateTime.Today); }")
            .WithoutTheCore()
            .RunAsync();

    private static Task Sends(string statements, params DiagnosticResult[] reports) => Sends(statements, "Rota/Rota.cs", reports);

    private static Task Sends(string statements, string path, params DiagnosticResult[] reports)
        => new Case<ALIS047PlaceholderTakesNoDate>()
            .WithFile(path,
                $$"""
                using System;
                using Alis.Reactive.TriggersAndPipelines;
                using Alis.Reactive.ValuesAndSources;

                namespace TestProject.Rota;

                public sealed class Stay
                {
                    public DateTime On { get; set; }
                }

                public sealed class ShiftRequest
                {
                    public DateTime On { get; set; }

                    public DateTime? Until { get; set; }

                    public DateTimeOffset Since { get; set; }

                    public DateTimeOffset? Seen { get; set; }

                    public int Ward { get; set; }

                    public string Name { get; set; } = "";

                    public TimeSpan Starts { get; set; }

                    public Stay Stay { get; set; } = new();
                }

                public static class RotaView
                {
                    public static void Send(QueryParts<ShiftRequest> query, QueriedParts<ShiftRequest> queried, BodyParts<ShiftRequest> body, BodiedParts<ShiftRequest> bodied, WholeBodyParts<ShiftRequest> whole, ITypedSource<DateTime> day, DateTimeOffset instant, ShiftRequest other)
                    {
                        {{statements}}
                    }
                }
                """)
            .Expecting(reports)
            .RunAsync();

    private static DiagnosticResult ADate(int at, string member, string name)
        => new DiagnosticResult(ALIS047PlaceholderTakesNoDate.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"'{member}' is a date, and a date cannot fill the placeholder {name}: IIS refuses a time in a path segment. Name the member so it goes in the query.");
}
