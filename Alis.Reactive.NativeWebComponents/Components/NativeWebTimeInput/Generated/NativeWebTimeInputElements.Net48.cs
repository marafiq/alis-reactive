#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-time-input.</summary>
public sealed partial class NativeWebTimeInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTimeInputMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-time-input-segment.</summary>
public sealed partial class NativeWebTimeInputSegmentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTimeInputSegmentMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Input child used by this part.</summary>
    public NativeWebTimeInputSegmentMarkup Input(string label)
    {
        Markup.Child($"<input aria-label=\"{TextMarkup.Encode(label)}\" />");
        return this;
    }
}

/// <summary>The Razor helpers for the time-input entry.</summary>
public static class NativeWebTimeInputElements
{
    /// <summary>Builds a ui-time-input for composition inside another element.</summary>
    public static IHtmlString NativeWebTimeInput<TModel>(this HtmlHelper<TModel> html, Action<NativeWebTimeInputMarkup> configure)
    {
        var element = new NativeWebTimeInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-time-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTimeInput, TModel> NativeWebTimeInput<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTimeInputMarkup> configure)
    {
        var element = new NativeWebTimeInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTimeInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-time-input-segment for composition inside another element.</summary>
    public static IHtmlString NativeWebTimeInputSegment<TModel>(this HtmlHelper<TModel> html, Action<NativeWebTimeInputSegmentMarkup> configure)
    {
        var element = new NativeWebTimeInputSegmentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-time-input-segment and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTimeInputSegment, TModel> NativeWebTimeInputSegment<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTimeInputSegmentMarkup> configure)
    {
        var element = new NativeWebTimeInputSegmentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTimeInputSegment>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
