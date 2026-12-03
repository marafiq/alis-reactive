#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-otp-input.</summary>
public sealed partial class NativeWebOtpInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebOtpInputMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-otp-input-control.</summary>
public sealed partial class NativeWebOtpInputControlMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebOtpInputControlMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-otp-input-group.</summary>
public sealed partial class NativeWebOtpInputGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebOtpInputGroupMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-otp-input-separator.</summary>
public sealed partial class NativeWebOtpInputSeparatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebOtpInputSeparatorMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-otp-input-slot.</summary>
public sealed partial class NativeWebOtpInputSlotMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebOtpInputSlotMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the otp-input entry.</summary>
public static class NativeWebOtpInputElements
{
    /// <summary>Builds a ui-otp-input for composition inside another element.</summary>
    public static IHtmlString NativeWebOtpInput<TModel>(this HtmlHelper<TModel> html, Action<NativeWebOtpInputMarkup> configure)
    {
        var element = new NativeWebOtpInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-otp-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebOtpInput, TModel> NativeWebOtpInput<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebOtpInputMarkup> configure)
    {
        var element = new NativeWebOtpInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebOtpInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-otp-input-control for composition inside another element.</summary>
    public static IHtmlString NativeWebOtpInputControl<TModel>(this HtmlHelper<TModel> html, Action<NativeWebOtpInputControlMarkup> configure)
    {
        var element = new NativeWebOtpInputControlMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-otp-input-control and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebOtpInputControl, TModel> NativeWebOtpInputControl<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebOtpInputControlMarkup> configure)
    {
        var element = new NativeWebOtpInputControlMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebOtpInputControl>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-otp-input-group for composition inside another element.</summary>
    public static IHtmlString NativeWebOtpInputGroup<TModel>(this HtmlHelper<TModel> html, Action<NativeWebOtpInputGroupMarkup> configure)
    {
        var element = new NativeWebOtpInputGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-otp-input-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebOtpInputGroup, TModel> NativeWebOtpInputGroup<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebOtpInputGroupMarkup> configure)
    {
        var element = new NativeWebOtpInputGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebOtpInputGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-otp-input-separator for composition inside another element.</summary>
    public static IHtmlString NativeWebOtpInputSeparator<TModel>(this HtmlHelper<TModel> html, Action<NativeWebOtpInputSeparatorMarkup> configure)
    {
        var element = new NativeWebOtpInputSeparatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-otp-input-separator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebOtpInputSeparator, TModel> NativeWebOtpInputSeparator<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebOtpInputSeparatorMarkup> configure)
    {
        var element = new NativeWebOtpInputSeparatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebOtpInputSeparator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-otp-input-slot for composition inside another element.</summary>
    public static IHtmlString NativeWebOtpInputSlot<TModel>(this HtmlHelper<TModel> html, Action<NativeWebOtpInputSlotMarkup> configure)
    {
        var element = new NativeWebOtpInputSlotMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-otp-input-slot and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebOtpInputSlot, TModel> NativeWebOtpInputSlot<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebOtpInputSlotMarkup> configure)
    {
        var element = new NativeWebOtpInputSlotMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebOtpInputSlot>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
