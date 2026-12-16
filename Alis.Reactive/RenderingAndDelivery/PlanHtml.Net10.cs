#if NET10_0_OR_GREATER
using System;
using System.Linq;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.PathsAndWire;
using Alis.Reactive.Tracing;
using Alis.Reactive.TriggersAndPipelines;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Alis.Reactive.RenderingAndDelivery;

/// <summary>
/// The two doors of a view's plan: one opens it, and one writes it as the view's last line.
/// </summary>
public static class PlanHtml
{
    /// <summary>Opens the view's plan, which every door of the view that writes into it takes.</summary>
    /// <remarks>
    /// A view renders the plan it opens once, with <c>Html.RenderPlan(plan)</c> as its last line; the build refuses
    /// a plan that is opened and never rendered.
    /// </remarks>
    /// <returns>The plan.</returns>
    public static ReactivePlan<TModel> ReactivePlan<TModel>(this IHtmlHelper<TModel> html)
        => ViewPlans.Open<TModel>(RequestTimeZone.Of(html.ViewContext.HttpContext), new AppJson(() => html.ViewContext.HttpContext.RequestServices.GetRequiredService<IOptions<JsonOptions>>().Value.JsonSerializerOptions),
            () => html.ViewData.TemplateInfo.HtmlFieldPrefix,
            text => html.ViewData.TemplateInfo.GetFullHtmlFieldName(text),
            MvcText.IdFromName,
            () => ViewPaths.Of(html),
            () => html.ViewContext.HttpContext.RequestServices,
            () => RequestAntiforgery.Of(html.ViewContext.HttpContext),
            () => html.ViewContext.HttpContext.Request.PathBase.Value ?? "");

    /// <summary>Handles a trigger in the view's plan.</summary>
    /// <remarks>A view calls it once for each trigger it handles, before it renders the plan.</remarks>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The plan the view opened.</param>
    /// <param name="trigger">Names the trigger and the pipeline it runs.</param>
    public static void On<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, Action<Trigger<TModel>> trigger)
        => ViewPlans.On(plan, trigger);

    /// <summary>Marks an element so that a click at or inside it raises an app event that carries no payload.</summary>
    /// <remarks>Write it inside the element's tag: <c>&lt;button type="button" @Html.Raises(plan, WardEvents.Opened)&gt;</c>.</remarks>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The plan the view opened.</param>
    /// <param name="appEvent">The event, as the app declares it.</param>
    /// <returns>The attributes that mark the element.</returns>
    public static IHtmlContent Raises<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, AppEvent appEvent) => new HtmlString(MarkupRaise.Of(appEvent));

    /// <summary>Marks an element so that a click at or inside it raises an app event that declares a payload, with none.</summary>
    /// <remarks>Each member of the payload reads nothing in the event's handlers, as it reads when a step dispatches the event with no payload.</remarks>
    /// <typeparam name="TModel">The model of the view.</typeparam>
    /// <typeparam name="TPayload">The class of the payload the event declares.</typeparam>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The plan the view opened.</param>
    /// <param name="appEvent">The event, as the app declares it.</param>
    /// <returns>The attributes that mark the element.</returns>
    public static IHtmlContent Raises<TModel, TPayload>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, AppEvent<TPayload> appEvent) => new HtmlString(MarkupRaise.Of(appEvent));

    /// <summary>Marks an element so that a click at or inside it raises an app event with a payload.</summary>
    /// <remarks>
    /// Write it inside the element's tag. Each member is named as the app's JSON names it, and the event's handlers read
    /// the payload as they read a step's dispatch of it. Markup carries each member as text, so a member that holds a
    /// record or a list, or a number or a bool its handlers would not take back from that text, as one its own JSON
    /// converter writes, is refused where the view renders, naming p.Dispatch.
    /// </remarks>
    /// <typeparam name="TModel">The model of the view.</typeparam>
    /// <typeparam name="TPayload">The class of the payload.</typeparam>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The plan the view opened.</param>
    /// <param name="appEvent">The event, as the app declares it.</param>
    /// <param name="payload">The payload each click raises the event with.</param>
    /// <returns>The attributes that mark the element.</returns>
    public static IHtmlContent Raises<TModel, TPayload>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, AppEvent<TPayload> appEvent, TPayload payload)
        => new HtmlString(MarkupRaise.Of(appEvent, payload, plan.Writer.Content.Json));

    /// <summary>Writes the view's plan into the page, as the view's last line.</summary>
    /// <remarks>
    /// The build refuses a plan rendered twice and a door that takes the plan after it rendered, since the page
    /// would run its handlers twice or never run what was written late. Where the build cannot follow the view's
    /// code, as inside a section, rendering the view fails with the same message.
    /// </remarks>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The plan the view opened.</param>
    /// <returns>The plan's script.</returns>
    public static IHtmlContent RenderPlan<TModel>(this IHtmlHelper html, ReactivePlan<TModel> plan)
        => new HtmlString(ViewPlans.ScriptOf(plan, html.ViewData.TemplateInfo.HtmlFieldPrefix, () => ViewPaths.Of(html),
            () => (html.ViewContext.HttpContext.RequestServices.GetService<ReactiveTracing>() ?? new ReactiveTracing()).Console));
}
#endif
