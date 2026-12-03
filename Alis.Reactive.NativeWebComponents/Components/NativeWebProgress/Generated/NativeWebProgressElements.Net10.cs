#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-progress.</summary>
public sealed partial class NativeWebProgressMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebProgressMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-progress-indicator.</summary>
public sealed partial class NativeWebProgressIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebProgressIndicatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-progress-label.</summary>
public sealed partial class NativeWebProgressLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebProgressLabelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-progress-track.</summary>
public sealed partial class NativeWebProgressTrackMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebProgressTrackMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-progress-value.</summary>
public sealed partial class NativeWebProgressValueMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebProgressValueMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the progress entry.</summary>
public static class NativeWebProgressElements
{
    /// <summary>Builds a ui-progress for composition inside another element.</summary>
    public static IHtmlContent NativeWebProgress<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebProgressMarkup> configure)
    {
        var element = new NativeWebProgressMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-progress and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebProgress, TModel> NativeWebProgress<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebProgressMarkup> configure)
    {
        var element = new NativeWebProgressMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebProgress>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-progress-indicator for composition inside another element.</summary>
    public static IHtmlContent NativeWebProgressIndicator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebProgressIndicatorMarkup> configure)
    {
        var element = new NativeWebProgressIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-progress-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebProgressIndicator, TModel> NativeWebProgressIndicator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebProgressIndicatorMarkup> configure)
    {
        var element = new NativeWebProgressIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebProgressIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-progress-label for composition inside another element.</summary>
    public static IHtmlContent NativeWebProgressLabel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebProgressLabelMarkup> configure)
    {
        var element = new NativeWebProgressLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-progress-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebProgressLabel, TModel> NativeWebProgressLabel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebProgressLabelMarkup> configure)
    {
        var element = new NativeWebProgressLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebProgressLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-progress-track for composition inside another element.</summary>
    public static IHtmlContent NativeWebProgressTrack<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebProgressTrackMarkup> configure)
    {
        var element = new NativeWebProgressTrackMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-progress-track and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebProgressTrack, TModel> NativeWebProgressTrack<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebProgressTrackMarkup> configure)
    {
        var element = new NativeWebProgressTrackMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebProgressTrack>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-progress-value for composition inside another element.</summary>
    public static IHtmlContent NativeWebProgressValue<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebProgressValueMarkup> configure)
    {
        var element = new NativeWebProgressValueMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-progress-value and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebProgressValue, TModel> NativeWebProgressValue<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebProgressValueMarkup> configure)
    {
        var element = new NativeWebProgressValueMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebProgressValue>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
