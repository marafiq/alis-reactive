#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-date-picker.</summary>
public sealed partial class NativeWebDatePickerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDatePickerMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-date-picker-clear.</summary>
public sealed partial class NativeWebDatePickerClearMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDatePickerClearMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-date-picker-content.</summary>
public sealed partial class NativeWebDatePickerContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDatePickerContentMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-date-picker-hint.</summary>
public sealed partial class NativeWebDatePickerHintMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDatePickerHintMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-date-picker-input.</summary>
public sealed partial class NativeWebDatePickerInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDatePickerInputMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Input child used by this part.</summary>
    public NativeWebDatePickerInputMarkup Input(string label)
    {
        Markup.Child($"<input aria-label=\"{TextMarkup.Encode(label)}\" />");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-date-picker-preset.</summary>
public sealed partial class NativeWebDatePickerPresetMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDatePickerPresetMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-date-picker-trigger.</summary>
public sealed partial class NativeWebDatePickerTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDatePickerTriggerMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebDatePickerTriggerMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebDatePickerTriggerMarkup Button(IHtmlString content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>The Razor helpers for the date-picker entry.</summary>
public static class NativeWebDatePickerElements
{
    /// <summary>Builds a ui-date-picker for composition inside another element.</summary>
    public static IHtmlString NativeWebDatePicker<TModel>(this HtmlHelper<TModel> html, Action<NativeWebDatePickerMarkup> configure)
    {
        var element = new NativeWebDatePickerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-date-picker and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDatePicker, TModel> NativeWebDatePicker<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDatePickerMarkup> configure)
    {
        var element = new NativeWebDatePickerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDatePicker>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-date-picker-clear for composition inside another element.</summary>
    public static IHtmlString NativeWebDatePickerClear<TModel>(this HtmlHelper<TModel> html, Action<NativeWebDatePickerClearMarkup> configure)
    {
        var element = new NativeWebDatePickerClearMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-date-picker-clear and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDatePickerClear, TModel> NativeWebDatePickerClear<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDatePickerClearMarkup> configure)
    {
        var element = new NativeWebDatePickerClearMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDatePickerClear>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-date-picker-content for composition inside another element.</summary>
    public static IHtmlString NativeWebDatePickerContent<TModel>(this HtmlHelper<TModel> html, Action<NativeWebDatePickerContentMarkup> configure)
    {
        var element = new NativeWebDatePickerContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-date-picker-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDatePickerContent, TModel> NativeWebDatePickerContent<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDatePickerContentMarkup> configure)
    {
        var element = new NativeWebDatePickerContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDatePickerContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-date-picker-hint for composition inside another element.</summary>
    public static IHtmlString NativeWebDatePickerHint<TModel>(this HtmlHelper<TModel> html, Action<NativeWebDatePickerHintMarkup> configure)
    {
        var element = new NativeWebDatePickerHintMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-date-picker-hint and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDatePickerHint, TModel> NativeWebDatePickerHint<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDatePickerHintMarkup> configure)
    {
        var element = new NativeWebDatePickerHintMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDatePickerHint>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-date-picker-input for composition inside another element.</summary>
    public static IHtmlString NativeWebDatePickerInput<TModel>(this HtmlHelper<TModel> html, Action<NativeWebDatePickerInputMarkup> configure)
    {
        var element = new NativeWebDatePickerInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-date-picker-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDatePickerInput, TModel> NativeWebDatePickerInput<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDatePickerInputMarkup> configure)
    {
        var element = new NativeWebDatePickerInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDatePickerInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-date-picker-preset for composition inside another element.</summary>
    public static IHtmlString NativeWebDatePickerPreset<TModel>(this HtmlHelper<TModel> html, Action<NativeWebDatePickerPresetMarkup> configure)
    {
        var element = new NativeWebDatePickerPresetMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-date-picker-preset and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDatePickerPreset, TModel> NativeWebDatePickerPreset<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDatePickerPresetMarkup> configure)
    {
        var element = new NativeWebDatePickerPresetMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDatePickerPreset>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-date-picker-trigger for composition inside another element.</summary>
    public static IHtmlString NativeWebDatePickerTrigger<TModel>(this HtmlHelper<TModel> html, Action<NativeWebDatePickerTriggerMarkup> configure)
    {
        var element = new NativeWebDatePickerTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-date-picker-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDatePickerTrigger, TModel> NativeWebDatePickerTrigger<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDatePickerTriggerMarkup> configure)
    {
        var element = new NativeWebDatePickerTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDatePickerTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
