#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-listbox.</summary>
public sealed partial class NativeWebListboxMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-listbox-group.</summary>
public sealed partial class NativeWebListboxGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxGroupMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-listbox-group-label.</summary>
public sealed partial class NativeWebListboxGroupLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxGroupLabelMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-listbox-item.</summary>
public sealed partial class NativeWebListboxItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxItemMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-listbox-item-icon.</summary>
public sealed partial class NativeWebListboxItemIconMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxItemIconMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-listbox-item-indicator.</summary>
public sealed partial class NativeWebListboxItemIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxItemIndicatorMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-listbox-separator.</summary>
public sealed partial class NativeWebListboxSeparatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebListboxSeparatorMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the listbox entry.</summary>
public static class NativeWebListboxElements
{
    /// <summary>Builds a ui-listbox for composition inside another element.</summary>
    public static IHtmlString NativeWebListbox<TModel>(this HtmlHelper<TModel> html, Action<NativeWebListboxMarkup> configure)
    {
        var element = new NativeWebListboxMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListbox, TModel> NativeWebListbox<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxMarkup> configure)
    {
        var element = new NativeWebListboxMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListbox>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-listbox-group for composition inside another element.</summary>
    public static IHtmlString NativeWebListboxGroup<TModel>(this HtmlHelper<TModel> html, Action<NativeWebListboxGroupMarkup> configure)
    {
        var element = new NativeWebListboxGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListboxGroup, TModel> NativeWebListboxGroup<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxGroupMarkup> configure)
    {
        var element = new NativeWebListboxGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListboxGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-listbox-group-label for composition inside another element.</summary>
    public static IHtmlString NativeWebListboxGroupLabel<TModel>(this HtmlHelper<TModel> html, Action<NativeWebListboxGroupLabelMarkup> configure)
    {
        var element = new NativeWebListboxGroupLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox-group-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListboxGroupLabel, TModel> NativeWebListboxGroupLabel<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxGroupLabelMarkup> configure)
    {
        var element = new NativeWebListboxGroupLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListboxGroupLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-listbox-item for composition inside another element.</summary>
    public static IHtmlString NativeWebListboxItem<TModel>(this HtmlHelper<TModel> html, Action<NativeWebListboxItemMarkup> configure)
    {
        var element = new NativeWebListboxItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListboxItem, TModel> NativeWebListboxItem<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxItemMarkup> configure)
    {
        var element = new NativeWebListboxItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListboxItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-listbox-item-icon for composition inside another element.</summary>
    public static IHtmlString NativeWebListboxItemIcon<TModel>(this HtmlHelper<TModel> html, Action<NativeWebListboxItemIconMarkup> configure)
    {
        var element = new NativeWebListboxItemIconMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox-item-icon and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListboxItemIcon, TModel> NativeWebListboxItemIcon<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxItemIconMarkup> configure)
    {
        var element = new NativeWebListboxItemIconMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListboxItemIcon>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-listbox-item-indicator for composition inside another element.</summary>
    public static IHtmlString NativeWebListboxItemIndicator<TModel>(this HtmlHelper<TModel> html, Action<NativeWebListboxItemIndicatorMarkup> configure)
    {
        var element = new NativeWebListboxItemIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox-item-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListboxItemIndicator, TModel> NativeWebListboxItemIndicator<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxItemIndicatorMarkup> configure)
    {
        var element = new NativeWebListboxItemIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListboxItemIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-listbox-separator for composition inside another element.</summary>
    public static IHtmlString NativeWebListboxSeparator<TModel>(this HtmlHelper<TModel> html, Action<NativeWebListboxSeparatorMarkup> configure)
    {
        var element = new NativeWebListboxSeparatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-listbox-separator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebListboxSeparator, TModel> NativeWebListboxSeparator<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebListboxSeparatorMarkup> configure)
    {
        var element = new NativeWebListboxSeparatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebListboxSeparator>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
