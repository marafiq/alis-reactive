#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-resizable.</summary>
public sealed partial class NativeWebResizableMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebResizableMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-resizable-handle.</summary>
public sealed partial class NativeWebResizableHandleMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebResizableHandleMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-resizable-panel.</summary>
public sealed partial class NativeWebResizablePanelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebResizablePanelMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the resizable entry.</summary>
public static class NativeWebResizableElements
{
    /// <summary>Builds a ui-resizable for composition inside another element.</summary>
    public static IHtmlString NativeWebResizable<TModel>(this HtmlHelper<TModel> html, Action<NativeWebResizableMarkup> configure)
    {
        var element = new NativeWebResizableMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-resizable and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebResizable, TModel> NativeWebResizable<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebResizableMarkup> configure)
    {
        var element = new NativeWebResizableMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebResizable>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-resizable-handle for composition inside another element.</summary>
    public static IHtmlString NativeWebResizableHandle<TModel>(this HtmlHelper<TModel> html, Action<NativeWebResizableHandleMarkup> configure)
    {
        var element = new NativeWebResizableHandleMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-resizable-handle and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebResizableHandle, TModel> NativeWebResizableHandle<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebResizableHandleMarkup> configure)
    {
        var element = new NativeWebResizableHandleMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebResizableHandle>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-resizable-panel for composition inside another element.</summary>
    public static IHtmlString NativeWebResizablePanel<TModel>(this HtmlHelper<TModel> html, Action<NativeWebResizablePanelMarkup> configure)
    {
        var element = new NativeWebResizablePanelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-resizable-panel and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebResizablePanel, TModel> NativeWebResizablePanel<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebResizablePanelMarkup> configure)
    {
        var element = new NativeWebResizablePanelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebResizablePanel>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
