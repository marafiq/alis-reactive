using System;
using System.Linq;
using System.Text.Json;
using Alis.Reactive.Conditions;
using Alis.Reactive.Declarations;
using Alis.Reactive.RenderingAndDelivery;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.TriggersAndPipelines;
using Alis.Reactive.ValuesAndSources;
using NUnit.Framework;

namespace Alis.Reactive.ModuleTests.Conditions;

[TestFixture]
[SetCulture("en-US")]
public sealed class WhenAComparisonMeetsAValueTheAppsConverterWrites
{
    private const string ScriptOpen = "<script type=\"application/json\" data-reactive-plan>";
    private const string ScriptClose = "</script>";

    private const string ReadingCharged = "{\"kind\":\"data\",\"path\":[{\"name\":\"charged\",\"requires\":[],\"absent\":{\"kind\":\"start\",\"value\":0}}],\"target\":" +
        "{\"kind\":\"get\",\"path\":[\"value\"],\"members\":\"optional\",\"target\":{\"kind\":\"get\",\"path\":[\"body\"],\"members\":\"required\",\"target\":{\"kind\":\"ref\",\"name\":\"reply1\"}}}}";

    private const string CartCharged = "{\"kind\":\"get\",\"path\":[\"charged\"],\"members\":\"required\",\"target\":{\"kind\":\"obj\",\"id\":\"cart\"}}";

    [Test]
    public void a_charge_the_apps_converter_writes_is_not_compared_with_one_a_component_holds_and_the_refusal_names_the_comparison_and_the_read()
        => Assert.That(
            () => Rendered((reading, cart) => reading.Read(read => read.Charged).Eq(cart.Charged), json => json.Converters.Add(new DecimalText())),
            Throws.InvalidOperationException.With.Message.EqualTo(
                "A condition compares two values, and the app's JSON converter writes 'read.Charged' unlike JavaScript's value, so the browser does not compare them as .NET does; compare them on the server."));

    [Test]
    public void a_charge_the_apps_options_write_as_a_number_is_compared_with_one_a_component_holds()
    {
        var plan = Rendered((reading, cart) => reading.Read(read => read.Charged).Eq(cart.Charged), _ => { });

        Assert.That(Condition(plan).GetRawText(), Is.EqualTo("{\"kind\":\"op\",\"op\":\"eq\",\"args\":[" + ReadingCharged + "," + CartCharged + "]}"));
        Assert.That(PlanSchema.ProblemsOf(plan), Is.Empty);
    }

    [Test]
    public void a_seal_the_apps_converter_writes_is_not_looked_up_in_a_list_a_component_holds_and_the_refusal_names_the_comparison_and_the_read()
        => Assert.That(
            () => Rendered((reading, cart) => reading.Read(read => read.Seal).In(cart.Seals), json => json.Converters.Add(new SealText())),
            Throws.InvalidOperationException.With.Message.EqualTo(
                "A condition compares two values, and the app's JSON converter writes 'read.Seal' unlike JavaScript's value, so the browser does not compare them as .NET does; compare them on the server."));

    [Test]
    public void a_charge_the_apps_converter_writes_is_not_ordered_against_one_a_component_holds_and_the_refusal_names_the_ordering_and_the_read()
        => Assert.That(
            () => Rendered((reading, cart) => reading.Read(read => read.Charged).Gt(cart.Charged), json => json.Converters.Add(new DecimalText())),
            Throws.InvalidOperationException.With.Message.EqualTo(
                "A condition orders 'read.Charged', which the app's JSON converter writes unlike JavaScript's value, so the browser does not order it as .NET does; order it on the server."));

    [Test]
    public void a_charge_the_apps_options_write_as_a_number_is_ordered_against_one_a_component_holds()
    {
        var plan = Rendered((reading, cart) => reading.Read(read => read.Charged).Gt(cart.Charged), _ => { });

        Assert.That(Condition(plan).GetRawText(), Is.EqualTo("{\"kind\":\"op\",\"op\":\"gt\",\"args\":[" + ReadingCharged + "," + CartCharged + "]}"));
        Assert.That(PlanSchema.ProblemsOf(plan), Is.Empty);
    }

    private static string Rendered(Func<ReadOnly<CartReading>, DoseCart, TypedSource<bool>> condition, Action<JsonSerializerOptions> json)
    {
        var html = Views.Of(new DoseRound("North"), json, app => app.AddReactiveRequests(requests => requests.NoAntiforgery()));
        var plan = html.ReactivePlan<DoseRound>();
        html.On(plan, trigger => trigger.DomReady(pipeline =>
        {
            var cart = pipeline.Component<DoseCart>("cart");
            pipeline.Get("/reading").OnSuccess<CartReading>((reading, pipeline) => pipeline
                .When(condition(reading.Body, cart))
                .Then(pipeline => pipeline.Element("reading").Text.Set("matched")));
        }));
        var rendered = Views.TextOf(html.RenderPlan(plan));
        return rendered[ScriptOpen.Length..^ScriptClose.Length];
    }

    private static JsonElement Condition(string plan)
    {
        var request = JsonDocument.Parse(plan).RootElement.GetProperty("handlers")[0].GetProperty("do").EnumerateArray()
            .Single(step => step.GetProperty("kind").GetString() == "request");
        return request.GetProperty("success").GetProperty("do")[0].GetProperty("when");
    }
}

public sealed record CartReading(decimal Charged, Seal Seal);
