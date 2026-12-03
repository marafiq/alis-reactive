#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-toolbar.</summary>
public sealed partial class NativeWebToolbarMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToolbarMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-toolbar-button.</summary>
public sealed partial class NativeWebToolbarButtonMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToolbarButtonMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebToolbarButtonMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebToolbarButtonMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-toolbar-group.</summary>
public sealed partial class NativeWebToolbarGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToolbarGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-toolbar-input.</summary>
public sealed partial class NativeWebToolbarInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToolbarInputMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Input child used by this part.</summary>
    public NativeWebToolbarInputMarkup Input(string label)
    {
        Markup.Child($"<input aria-label=\"{TextMarkup.Encode(label)}\" />");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-toolbar-link.</summary>
public sealed partial class NativeWebToolbarLinkMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToolbarLinkMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebToolbarLinkMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-toolbar-separator.</summary>
public sealed partial class NativeWebToolbarSeparatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToolbarSeparatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the toolbar entry.</summary>
public static class NativeWebToolbarElements
{
    /// <summary>Builds a ui-toolbar for composition inside another element.</summary>
    public static IHtmlContent NativeWebToolbar<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToolbarMarkup> configure)
    {
        var element = new NativeWebToolbarMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toolbar and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToolbar, TModel> NativeWebToolbar<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToolbarMarkup> configure)
    {
        var element = new NativeWebToolbarMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToolbar>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-toolbar-button for composition inside another element.</summary>
    public static IHtmlContent NativeWebToolbarButton<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToolbarButtonMarkup> configure)
    {
        var element = new NativeWebToolbarButtonMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toolbar-button and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToolbarButton, TModel> NativeWebToolbarButton<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToolbarButtonMarkup> configure)
    {
        var element = new NativeWebToolbarButtonMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToolbarButton>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-toolbar-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebToolbarGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToolbarGroupMarkup> configure)
    {
        var element = new NativeWebToolbarGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toolbar-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToolbarGroup, TModel> NativeWebToolbarGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToolbarGroupMarkup> configure)
    {
        var element = new NativeWebToolbarGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToolbarGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-toolbar-input for composition inside another element.</summary>
    public static IHtmlContent NativeWebToolbarInput<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToolbarInputMarkup> configure)
    {
        var element = new NativeWebToolbarInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toolbar-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToolbarInput, TModel> NativeWebToolbarInput<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToolbarInputMarkup> configure)
    {
        var element = new NativeWebToolbarInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToolbarInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-toolbar-link for composition inside another element.</summary>
    public static IHtmlContent NativeWebToolbarLink<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToolbarLinkMarkup> configure)
    {
        var element = new NativeWebToolbarLinkMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toolbar-link and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToolbarLink, TModel> NativeWebToolbarLink<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToolbarLinkMarkup> configure)
    {
        var element = new NativeWebToolbarLinkMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToolbarLink>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-toolbar-separator for composition inside another element.</summary>
    public static IHtmlContent NativeWebToolbarSeparator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToolbarSeparatorMarkup> configure)
    {
        var element = new NativeWebToolbarSeparatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toolbar-separator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToolbarSeparator, TModel> NativeWebToolbarSeparator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToolbarSeparatorMarkup> configure)
    {
        var element = new NativeWebToolbarSeparatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToolbarSeparator>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
