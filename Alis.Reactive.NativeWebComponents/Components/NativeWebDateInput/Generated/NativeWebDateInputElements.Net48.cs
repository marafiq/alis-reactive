#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-date-input.</summary>
public sealed partial class NativeWebDateInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDateInputMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-date-input-segment.</summary>
public sealed partial class NativeWebDateInputSegmentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDateInputSegmentMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Input child used by this part.</summary>
    public NativeWebDateInputSegmentMarkup Input(string label)
    {
        Markup.Child($"<input aria-label=\"{TextMarkup.Encode(label)}\" />");
        return this;
    }
}

/// <summary>The Razor helpers for the date-input entry.</summary>
public static class NativeWebDateInputElements
{
    /// <summary>Builds a ui-date-input for composition inside another element.</summary>
    public static IHtmlString NativeWebDateInput<TModel>(this HtmlHelper<TModel> html, Action<NativeWebDateInputMarkup> configure)
    {
        var element = new NativeWebDateInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-date-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDateInput, TModel> NativeWebDateInput<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDateInputMarkup> configure)
    {
        var element = new NativeWebDateInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDateInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-date-input-segment for composition inside another element.</summary>
    public static IHtmlString NativeWebDateInputSegment<TModel>(this HtmlHelper<TModel> html, Action<NativeWebDateInputSegmentMarkup> configure)
    {
        var element = new NativeWebDateInputSegmentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-date-input-segment and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDateInputSegment, TModel> NativeWebDateInputSegment<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDateInputSegmentMarkup> configure)
    {
        var element = new NativeWebDateInputSegmentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDateInputSegment>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
