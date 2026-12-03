#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-tree.</summary>
public sealed partial class NativeWebTreeMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTreeMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tree-group.</summary>
public sealed partial class NativeWebTreeGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTreeGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tree-item.</summary>
public sealed partial class NativeWebTreeItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTreeItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tree-item-checkbox.</summary>
public sealed partial class NativeWebTreeItemCheckboxMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTreeItemCheckboxMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tree-item-indicator.</summary>
public sealed partial class NativeWebTreeItemIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTreeItemIndicatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tree-item-label.</summary>
public sealed partial class NativeWebTreeItemLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTreeItemLabelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the tree entry.</summary>
public static class NativeWebTreeElements
{
    /// <summary>Builds a ui-tree for composition inside another element.</summary>
    public static IHtmlContent NativeWebTree<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTreeMarkup> configure)
    {
        var element = new NativeWebTreeMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tree and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTree, TModel> NativeWebTree<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTreeMarkup> configure)
    {
        var element = new NativeWebTreeMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTree>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tree-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebTreeGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTreeGroupMarkup> configure)
    {
        var element = new NativeWebTreeGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tree-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTreeGroup, TModel> NativeWebTreeGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTreeGroupMarkup> configure)
    {
        var element = new NativeWebTreeGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTreeGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tree-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebTreeItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTreeItemMarkup> configure)
    {
        var element = new NativeWebTreeItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tree-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTreeItem, TModel> NativeWebTreeItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTreeItemMarkup> configure)
    {
        var element = new NativeWebTreeItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTreeItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tree-item-checkbox for composition inside another element.</summary>
    public static IHtmlContent NativeWebTreeItemCheckbox<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTreeItemCheckboxMarkup> configure)
    {
        var element = new NativeWebTreeItemCheckboxMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tree-item-checkbox and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTreeItemCheckbox, TModel> NativeWebTreeItemCheckbox<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTreeItemCheckboxMarkup> configure)
    {
        var element = new NativeWebTreeItemCheckboxMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTreeItemCheckbox>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tree-item-indicator for composition inside another element.</summary>
    public static IHtmlContent NativeWebTreeItemIndicator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTreeItemIndicatorMarkup> configure)
    {
        var element = new NativeWebTreeItemIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tree-item-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTreeItemIndicator, TModel> NativeWebTreeItemIndicator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTreeItemIndicatorMarkup> configure)
    {
        var element = new NativeWebTreeItemIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTreeItemIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tree-item-label for composition inside another element.</summary>
    public static IHtmlContent NativeWebTreeItemLabel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTreeItemLabelMarkup> configure)
    {
        var element = new NativeWebTreeItemLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tree-item-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTreeItemLabel, TModel> NativeWebTreeItemLabel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTreeItemLabelMarkup> configure)
    {
        var element = new NativeWebTreeItemLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTreeItemLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Registers a promise with action and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebTree.ActionEventArgs>, TModel> NativeWebTreeActionWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebTree.ActionEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "action")));
}
#endif
