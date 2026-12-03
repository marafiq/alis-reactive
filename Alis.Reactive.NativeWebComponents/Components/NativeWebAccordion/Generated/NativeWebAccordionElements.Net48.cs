#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-accordion.</summary>
public sealed partial class NativeWebAccordionMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAccordionMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-accordion-header.</summary>
public sealed partial class NativeWebAccordionHeaderMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAccordionHeaderMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Heading child used by this part.</summary>
    public NativeWebAccordionHeaderMarkup Heading(IHtmlString content)
    {
        Markup.Child($"<h3>{FieldMarkup.Child(content)}</h3>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-accordion-item.</summary>
public sealed partial class NativeWebAccordionItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAccordionItemMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-accordion-panel.</summary>
public sealed partial class NativeWebAccordionPanelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAccordionPanelMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-accordion-trigger.</summary>
public sealed partial class NativeWebAccordionTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAccordionTriggerMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebAccordionTriggerMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebAccordionTriggerMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebAccordionTriggerMarkup Button(IHtmlString content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>The Razor helpers for the accordion entry.</summary>
public static class NativeWebAccordionElements
{
    /// <summary>Builds a ui-accordion for composition inside another element.</summary>
    public static IHtmlString NativeWebAccordion<TModel>(this HtmlHelper<TModel> html, Action<NativeWebAccordionMarkup> configure)
    {
        var element = new NativeWebAccordionMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-accordion and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAccordion, TModel> NativeWebAccordion<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAccordionMarkup> configure)
    {
        var element = new NativeWebAccordionMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAccordion>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-accordion-header for composition inside another element.</summary>
    public static IHtmlString NativeWebAccordionHeader<TModel>(this HtmlHelper<TModel> html, Action<NativeWebAccordionHeaderMarkup> configure)
    {
        var element = new NativeWebAccordionHeaderMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-accordion-header and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAccordionHeader, TModel> NativeWebAccordionHeader<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAccordionHeaderMarkup> configure)
    {
        var element = new NativeWebAccordionHeaderMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAccordionHeader>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-accordion-item for composition inside another element.</summary>
    public static IHtmlString NativeWebAccordionItem<TModel>(this HtmlHelper<TModel> html, Action<NativeWebAccordionItemMarkup> configure)
    {
        var element = new NativeWebAccordionItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-accordion-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAccordionItem, TModel> NativeWebAccordionItem<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAccordionItemMarkup> configure)
    {
        var element = new NativeWebAccordionItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAccordionItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-accordion-panel for composition inside another element.</summary>
    public static IHtmlString NativeWebAccordionPanel<TModel>(this HtmlHelper<TModel> html, Action<NativeWebAccordionPanelMarkup> configure)
    {
        var element = new NativeWebAccordionPanelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-accordion-panel and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAccordionPanel, TModel> NativeWebAccordionPanel<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAccordionPanelMarkup> configure)
    {
        var element = new NativeWebAccordionPanelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAccordionPanel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-accordion-trigger for composition inside another element.</summary>
    public static IHtmlString NativeWebAccordionTrigger<TModel>(this HtmlHelper<TModel> html, Action<NativeWebAccordionTriggerMarkup> configure)
    {
        var element = new NativeWebAccordionTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-accordion-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAccordionTrigger, TModel> NativeWebAccordionTrigger<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAccordionTriggerMarkup> configure)
    {
        var element = new NativeWebAccordionTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAccordionTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
