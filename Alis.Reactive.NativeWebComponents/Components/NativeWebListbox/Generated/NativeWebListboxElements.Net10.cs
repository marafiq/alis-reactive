#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-listbox.</summary>
public sealed partial class NativeWebListboxMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-listbox-group.</summary>
public sealed partial class NativeWebListboxGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-listbox-group-label.</summary>
public sealed partial class NativeWebListboxGroupLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxGroupLabelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-listbox-item.</summary>
public sealed partial class NativeWebListboxItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-listbox-item-icon.</summary>
public sealed partial class NativeWebListboxItemIconMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxItemIconMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-listbox-item-indicator.</summary>
public sealed partial class NativeWebListboxItemIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxItemIndicatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-listbox-separator.</summary>
public sealed partial class NativeWebListboxSeparatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxSeparatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the listbox entry.</summary>
public static class NativeWebListboxElements
{
    /// <summary>Builds a ui-listbox for composition inside another element.</summary>
    public static IHtmlContent NativeWebListbox<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebListboxMarkup> configure)
    {
        var element = new NativeWebListboxMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListbox, TModel> NativeWebListbox<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxMarkup> configure)
    {
        var element = new NativeWebListboxMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListbox>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-listbox-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebListboxGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebListboxGroupMarkup> configure)
    {
        var element = new NativeWebListboxGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListboxGroup, TModel> NativeWebListboxGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxGroupMarkup> configure)
    {
        var element = new NativeWebListboxGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListboxGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-listbox-group-label for composition inside another element.</summary>
    public static IHtmlContent NativeWebListboxGroupLabel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebListboxGroupLabelMarkup> configure)
    {
        var element = new NativeWebListboxGroupLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox-group-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListboxGroupLabel, TModel> NativeWebListboxGroupLabel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxGroupLabelMarkup> configure)
    {
        var element = new NativeWebListboxGroupLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListboxGroupLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-listbox-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebListboxItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebListboxItemMarkup> configure)
    {
        var element = new NativeWebListboxItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListboxItem, TModel> NativeWebListboxItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxItemMarkup> configure)
    {
        var element = new NativeWebListboxItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListboxItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-listbox-item-icon for composition inside another element.</summary>
    public static IHtmlContent NativeWebListboxItemIcon<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebListboxItemIconMarkup> configure)
    {
        var element = new NativeWebListboxItemIconMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox-item-icon and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListboxItemIcon, TModel> NativeWebListboxItemIcon<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxItemIconMarkup> configure)
    {
        var element = new NativeWebListboxItemIconMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListboxItemIcon>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-listbox-item-indicator for composition inside another element.</summary>
    public static IHtmlContent NativeWebListboxItemIndicator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebListboxItemIndicatorMarkup> configure)
    {
        var element = new NativeWebListboxItemIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox-item-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListboxItemIndicator, TModel> NativeWebListboxItemIndicator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxItemIndicatorMarkup> configure)
    {
        var element = new NativeWebListboxItemIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListboxItemIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-listbox-separator for composition inside another element.</summary>
    public static IHtmlContent NativeWebListboxSeparator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebListboxSeparatorMarkup> configure)
    {
        var element = new NativeWebListboxSeparatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox-separator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListboxSeparator, TModel> NativeWebListboxSeparator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxSeparatorMarkup> configure)
    {
        var element = new NativeWebListboxSeparatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListboxSeparator>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
