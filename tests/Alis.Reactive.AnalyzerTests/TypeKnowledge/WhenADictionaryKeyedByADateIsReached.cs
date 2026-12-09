using System.Threading.Tasks;
using Alis.Reactive.Analyzers.TypeKnowledge;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.TypeKnowledge;

[TestFixture]
public sealed class WhenADictionaryKeyedByADateIsReached
{
    private const string ADateTime = "DateTime";
    private const string AnInstant = "DateTimeOffset";

    [RefusedCase]
    public Task a_request_member_through_a_dictionary_keyed_by_a_date_is_refused_at_its_lambda()
        => Reaches("query.Query({|#0:r => r.ByDay[day]|}, 3);", Apart(0, "r => r.ByDay[day]", ADateTime));

    [RefusedCase]
    public Task a_request_member_through_a_dictionary_keyed_by_an_instant_is_refused()
        => Reaches("json.Set({|#0:r => r.BySeen[seen].Note|}, note);", Apart(0, "r => r.BySeen[seen].Note", AnInstant));

    [RefusedCase]
    public Task a_read_only_dictionary_a_request_input_sends_is_refused()
        => Reaches("json.Input({|#0:r => r.Rota[day]|}, input);", Apart(0, "r => r.Rota[day]", ADateTime));

    [RefusedCase]
    public Task an_input_the_pipeline_names_through_such_a_dictionary_is_refused()
        => Reaches("_ = pipeline.Input({|#0:m => m.ByDay[day]|});", Apart(0, "m => m.ByDay[day]", ADateTime));

    [RefusedCase]
    public Task an_input_field_through_a_dictionary_of_the_apps_own_class_is_refused()
        => Reaches("_ = Html.InputField(plan, {|#0:m => m.Diary[day]|});", Apart(0, "m => m.Diary[day]", ADateTime));

    [RefusedCase]
    public Task a_request_member_in_a_view_as_razor_writes_it_is_refused()
        => Reaches("query.Query({|#0:r => r.ByDay[day]|}, 3);", "Microsoft.CodeAnalysis.Razor.Compiler/Microsoft.NET.Sdk.Razor.SourceGenerators.RazorSourceGenerator/Rota_cshtml.g.cs", Apart(0, "r => r.ByDay[day]", ADateTime));

    [AcceptedCase]
    public Task dictionaries_keyed_by_text_and_by_a_number_are_accepted()
        => Reaches("query.Query(r => r.ByWard[\"North\"], 3).Query(r => r.ByBed[4], 3); _ = pipeline.Input(m => m.ByWard[\"North\"]);");

    [AcceptedCase]
    public Task a_dictionary_its_own_converter_writes_is_accepted()
        => Reaches("query.Query(r => r.Written[day], 3);");

    [AcceptedCase]
    public Task a_date_keyed_entry_a_method_of_the_apps_reads_is_accepted()
        => Reaches("_ = Reads.Of<RotaRequest, int>(r => r.ByDay[day]);");

    [AcceptedCase]
    public Task a_project_that_references_no_core_is_accepted()
        => new Case<ALIS050DictionaryKeyIsNamedAlike>()
            .WithFile("Rota/Rota.cs", "using System; using System.Collections.Generic; public sealed class QueryParts<T> { public QueryParts<T> Query<TValue>(System.Linq.Expressions.Expression<Func<T, TValue>> member, TValue value) => this; } public sealed class Day { public Dictionary<DateTime, int> ByDay { get; } = []; } public static class Rota { public static void Send(QueryParts<Day> parts, DateTime day) => parts.Query(r => r.ByDay[day], 3); }")
            .WithoutTheCore()
            .RunAsync();

    private static Task Reaches(string statements, params DiagnosticResult[] reports) => Reaches(statements, "Rota/Rota.cs", reports);

    private static Task Reaches(string statements, string path, params DiagnosticResult[] reports)
        => new Case<ALIS050DictionaryKeyIsNamedAlike>()
            .WithFile(path,
                $$"""
                using System;
                using System.Collections.Generic;
                using System.Linq.Expressions;
                using System.Text.Json;
                using System.Text.Json.Serialization;
                using Alis.Reactive.RenderingAndDelivery;
                using Alis.Reactive.TriggersAndPipelines;
                using Alis.Reactive.ValuesAndSources;
                using Microsoft.AspNetCore.Mvc.Rendering;

                namespace TestProject.Rota;

                public sealed class Entry
                {
                    public string Note { get; set; } = "";
                }

                public sealed class Diary : Dictionary<DateTime, int>;

                [JsonConverter(typeof(WrittenAsText))]
                public sealed class Written : Dictionary<DateTime, int>;

                public sealed class WrittenAsText : JsonConverter<Written>
                {
                    public override Written Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => [];

                    public override void Write(Utf8JsonWriter writer, Written value, JsonSerializerOptions options) => writer.WriteStringValue("");
                }

                public sealed class RotaRequest
                {
                    public Dictionary<DateTime, int> ByDay { get; set; } = [];

                    public Dictionary<DateTimeOffset, Entry> BySeen { get; set; } = [];

                    public IReadOnlyDictionary<DateTime, int> Rota { get; set; } = new Dictionary<DateTime, int>();

                    public Dictionary<string, int> ByWard { get; set; } = [];

                    public Dictionary<int, int> ByBed { get; set; } = [];

                    public Diary Diary { get; set; } = [];

                    public Written Written { get; set; } = [];
                }

                public static class Reads
                {
                    public static int Of<TModel, TValue>(Expression<Func<TModel, TValue>> member) => 0;
                }

                public static class RotaView
                {
                    public static void Send(IHtmlHelper<RotaRequest> Html, ReactivePlan<RotaRequest> plan, Pipeline<RotaRequest> pipeline, QueryParts<RotaRequest> query, JsonBody<RotaRequest> json, BoundInput<int> input, ITypedSource<string> note, DateTime day, DateTimeOffset seen)
                    {
                        {{statements}}
                    }
                }
                """)
            .Expecting(reports)
            .RunAsync();

    private static DiagnosticResult Apart(int at, string member, string key)
    {
        var (json, mvc) = key == ADateTime ? ("2026-11-17T08:30:00", "11/17/2026 08:30:00") : ("2026-11-17T08:30:00+00:00", "11/17/2026 08:30:00 +00:00");
        return new DiagnosticResult(ALIS050DictionaryKeyIsNamedAlike.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"'{member}' reaches an entry of a dictionary keyed by {key}, which cannot be sent: System.Text.Json and MVC's binding name write its keys apart, as {json} and {mvc}, so a JSON body and form data name one entry two ways; key it by text or a number");
    }
}
