#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-date-input.</summary>
public sealed partial class NativeWebDateInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDateInputMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-date-input-segment.</summary>
public sealed partial class NativeWebDateInputSegmentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDateInputSegmentMarkup Child(IHtmlContent child)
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
    public static IHtmlContent NativeWebDateInput<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDateInputMarkup> configure)
    {
        var element = new NativeWebDateInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-date-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDateInput, TModel> NativeWebDateInput<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDateInputMarkup> configure)
    {
        var element = new NativeWebDateInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDateInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-date-input-segment for composition inside another element.</summary>
    public static IHtmlContent NativeWebDateInputSegment<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDateInputSegmentMarkup> configure)
    {
        var element = new NativeWebDateInputSegmentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-date-input-segment and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDateInputSegment, TModel> NativeWebDateInputSegment<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDateInputSegmentMarkup> configure)
    {
        var element = new NativeWebDateInputSegmentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDateInputSegment>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
