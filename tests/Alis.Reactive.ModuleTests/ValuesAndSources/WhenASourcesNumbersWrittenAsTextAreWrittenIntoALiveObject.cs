using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.RenderingAndDelivery;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.TriggersAndPipelines;
using Alis.Reactive.Vendors;
using NUnit.Framework;

namespace Alis.Reactive.ModuleTests.ValuesAndSources;

[TestFixture]
[SetCulture("en-US")]
public sealed class WhenASourcesNumbersWrittenAsTextAreWrittenIntoALiveObject
{
    [Test]
    public void a_dictionary_whose_values_hold_numbers_the_apps_json_writes_as_text_is_refused()
        => Assert.That(() => Rendered(json => json.NumberHandling = JsonNumberHandling.WriteAsString, pipeline => pipeline.Get("/census").OnSuccess<CensusReply>((reply, pipeline) =>
                pipeline.Component<CensusPanel>("panel").Counts.Set(reply.Body.Read(b => b.Counts)))),
            Throws.InvalidOperationException.With.Message.EqualTo(
                "A value written into a live member is a dictionary whose values hold numbers written as text. Such a number reaches a live member by its member's name: pass the entries as a list of objects that name each key."));

    [Test]
    public void a_dictionary_whose_numbers_the_apps_json_writes_as_numbers_is_written_as_held()
    {
        var plan = Rendered(_ => { }, pipeline => pipeline.Get("/census").OnSuccess<CensusReply>((reply, pipeline) =>
            pipeline.Component<CensusPanel>("panel").Counts.Set(reply.Body.Read(b => b.Counts))));

        Assert.That(SetOf(plan, "counts").GetProperty("kind").GetString(), Is.EqualTo("data"));
        Assert.That(PlanSchema.ProblemsOf(plan), Is.Empty);
    }

    [Test]
    public void a_json_body_sends_a_dictionary_whose_numbers_the_apps_json_writes_as_text_as_the_endpoint_wrote_it()
    {
        var plan = Rendered(json => json.NumberHandling = JsonNumberHandling.WriteAsString | JsonNumberHandling.AllowReadingFromString, pipeline => pipeline.Get("/census")
            .OnSuccess<CensusReply>((reply, pipeline) => pipeline.Post<CensusReply>("/census", request => request.Json(body => body.Set(r => r.Counts, reply.Body.Read(b => b.Counts))))));

        Assert.That(PlanSchema.ProblemsOf(plan), Is.Empty);
    }

    private static string Rendered(Action<JsonSerializerOptions> json, Action<Pipeline<CensusDesk>> write)
    {
        var html = Views.Of(new CensusDesk(), json, services => services.AddReactiveRequests(requests => requests.NoAntiforgery()));
        var plan = html.ReactivePlan<CensusDesk>();
        html.On(plan, trigger => trigger.DomReady(write));
        var rendered = Views.TextOf(html.RenderPlan(plan));
        return rendered["<script type=\"application/json\" data-reactive-plan>".Length..^"</script>".Length];
    }

    private static JsonElement SetOf(string plan, string member)
    {
        using var document = JsonDocument.Parse(plan);
        return Sets(document.RootElement, member).Single().Clone();
    }

    private static IEnumerable<JsonElement> Sets(JsonElement node, string member) => node.ValueKind switch
    {
        JsonValueKind.Object when IsTheSet(node, member) => [node.GetProperty("value")],
        JsonValueKind.Object => node.EnumerateObject().SelectMany(held => Sets(held.Value, member)),
        JsonValueKind.Array => node.EnumerateArray().SelectMany(item => Sets(item, member)),
        _ => [],
    };

    private static bool IsTheSet(JsonElement node, string member)
        => node.TryGetProperty("kind", out var kind) && kind.ValueKind == JsonValueKind.String && kind.GetString() == "set"
            && node.TryGetProperty("path", out var path) && path.ValueKind == JsonValueKind.Array && path.GetArrayLength() == 1
            && path[0].ValueKind == JsonValueKind.String && path[0].GetString() == member;
}

public sealed class CensusDesk;

public sealed class CensusReply
{
    public Dictionary<string, int> Counts { get; init; } = [];
}

public sealed class CensusPanel : Component
{
    public override ComponentVendor Vendor => ComponentVendor.Native;

    public Property<Dictionary<string, int>> Counts => Property<Dictionary<string, int>>();
}
