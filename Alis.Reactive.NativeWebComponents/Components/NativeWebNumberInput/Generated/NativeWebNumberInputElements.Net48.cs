#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-number-input.</summary>
public sealed partial class NativeWebNumberInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNumberInputMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-number-input-control.</summary>
public sealed partial class NativeWebNumberInputControlMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNumberInputControlMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Input child used by this part.</summary>
    public NativeWebNumberInputControlMarkup Input(string label)
    {
        Markup.Child($"<input aria-label=\"{TextMarkup.Encode(label)}\" />");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-number-input-decrement.</summary>
public sealed partial class NativeWebNumberInputDecrementMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNumberInputDecrementMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebNumberInputDecrementMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebNumberInputDecrementMarkup Button(IHtmlString content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-number-input-group.</summary>
public sealed partial class NativeWebNumberInputGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNumberInputGroupMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-number-input-increment.</summary>
public sealed partial class NativeWebNumberInputIncrementMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNumberInputIncrementMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebNumberInputIncrementMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebNumberInputIncrementMarkup Button(IHtmlString content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-number-input-scrub-area.</summary>
public sealed partial class NativeWebNumberInputScrubAreaMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNumberInputScrubAreaMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-number-input-scrub-area-cursor.</summary>
public sealed partial class NativeWebNumberInputScrubAreaCursorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNumberInputScrubAreaCursorMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the number-input entry.</summary>
public static class NativeWebNumberInputElements
{
    /// <summary>Builds a ui-number-input for composition inside another element.</summary>
    public static IHtmlString NativeWebNumberInput<TModel>(this HtmlHelper<TModel> html, Action<NativeWebNumberInputMarkup> configure)
    {
        var element = new NativeWebNumberInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-number-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNumberInput, TModel> NativeWebNumberInput<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNumberInputMarkup> configure)
    {
        var element = new NativeWebNumberInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNumberInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-number-input-control for composition inside another element.</summary>
    public static IHtmlString NativeWebNumberInputControl<TModel>(this HtmlHelper<TModel> html, Action<NativeWebNumberInputControlMarkup> configure)
    {
        var element = new NativeWebNumberInputControlMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-number-input-control and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNumberInputControl, TModel> NativeWebNumberInputControl<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNumberInputControlMarkup> configure)
    {
        var element = new NativeWebNumberInputControlMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNumberInputControl>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-number-input-decrement for composition inside another element.</summary>
    public static IHtmlString NativeWebNumberInputDecrement<TModel>(this HtmlHelper<TModel> html, Action<NativeWebNumberInputDecrementMarkup> configure)
    {
        var element = new NativeWebNumberInputDecrementMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-number-input-decrement and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNumberInputDecrement, TModel> NativeWebNumberInputDecrement<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNumberInputDecrementMarkup> configure)
    {
        var element = new NativeWebNumberInputDecrementMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNumberInputDecrement>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-number-input-group for composition inside another element.</summary>
    public static IHtmlString NativeWebNumberInputGroup<TModel>(this HtmlHelper<TModel> html, Action<NativeWebNumberInputGroupMarkup> configure)
    {
        var element = new NativeWebNumberInputGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-number-input-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNumberInputGroup, TModel> NativeWebNumberInputGroup<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNumberInputGroupMarkup> configure)
    {
        var element = new NativeWebNumberInputGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNumberInputGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-number-input-increment for composition inside another element.</summary>
    public static IHtmlString NativeWebNumberInputIncrement<TModel>(this HtmlHelper<TModel> html, Action<NativeWebNumberInputIncrementMarkup> configure)
    {
        var element = new NativeWebNumberInputIncrementMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-number-input-increment and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNumberInputIncrement, TModel> NativeWebNumberInputIncrement<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNumberInputIncrementMarkup> configure)
    {
        var element = new NativeWebNumberInputIncrementMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNumberInputIncrement>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-number-input-scrub-area for composition inside another element.</summary>
    public static IHtmlString NativeWebNumberInputScrubArea<TModel>(this HtmlHelper<TModel> html, Action<NativeWebNumberInputScrubAreaMarkup> configure)
    {
        var element = new NativeWebNumberInputScrubAreaMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-number-input-scrub-area and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNumberInputScrubArea, TModel> NativeWebNumberInputScrubArea<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNumberInputScrubAreaMarkup> configure)
    {
        var element = new NativeWebNumberInputScrubAreaMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNumberInputScrubArea>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-number-input-scrub-area-cursor for composition inside another element.</summary>
    public static IHtmlString NativeWebNumberInputScrubAreaCursor<TModel>(this HtmlHelper<TModel> html, Action<NativeWebNumberInputScrubAreaCursorMarkup> configure)
    {
        var element = new NativeWebNumberInputScrubAreaCursorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-number-input-scrub-area-cursor and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNumberInputScrubAreaCursor, TModel> NativeWebNumberInputScrubAreaCursor<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNumberInputScrubAreaCursorMarkup> configure)
    {
        var element = new NativeWebNumberInputScrubAreaCursorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNumberInputScrubAreaCursor>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
