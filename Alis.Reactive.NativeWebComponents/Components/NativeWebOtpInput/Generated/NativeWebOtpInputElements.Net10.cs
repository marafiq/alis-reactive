#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-otp-input.</summary>
public sealed partial class NativeWebOtpInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebOtpInputMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-otp-input-control.</summary>
public sealed partial class NativeWebOtpInputControlMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebOtpInputControlMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-otp-input-group.</summary>
public sealed partial class NativeWebOtpInputGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebOtpInputGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-otp-input-separator.</summary>
public sealed partial class NativeWebOtpInputSeparatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebOtpInputSeparatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-otp-input-slot.</summary>
public sealed partial class NativeWebOtpInputSlotMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebOtpInputSlotMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the otp-input entry.</summary>
public static class NativeWebOtpInputElements
{
    /// <summary>Builds a ui-otp-input for composition inside another element.</summary>
    public static IHtmlContent NativeWebOtpInput<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebOtpInputMarkup> configure)
    {
        var element = new NativeWebOtpInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-otp-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebOtpInput, TModel> NativeWebOtpInput<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebOtpInputMarkup> configure)
    {
        var element = new NativeWebOtpInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebOtpInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-otp-input-control for composition inside another element.</summary>
    public static IHtmlContent NativeWebOtpInputControl<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebOtpInputControlMarkup> configure)
    {
        var element = new NativeWebOtpInputControlMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-otp-input-control and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebOtpInputControl, TModel> NativeWebOtpInputControl<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebOtpInputControlMarkup> configure)
    {
        var element = new NativeWebOtpInputControlMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebOtpInputControl>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-otp-input-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebOtpInputGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebOtpInputGroupMarkup> configure)
    {
        var element = new NativeWebOtpInputGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-otp-input-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebOtpInputGroup, TModel> NativeWebOtpInputGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebOtpInputGroupMarkup> configure)
    {
        var element = new NativeWebOtpInputGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebOtpInputGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-otp-input-separator for composition inside another element.</summary>
    public static IHtmlContent NativeWebOtpInputSeparator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebOtpInputSeparatorMarkup> configure)
    {
        var element = new NativeWebOtpInputSeparatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-otp-input-separator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebOtpInputSeparator, TModel> NativeWebOtpInputSeparator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebOtpInputSeparatorMarkup> configure)
    {
        var element = new NativeWebOtpInputSeparatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebOtpInputSeparator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-otp-input-slot for composition inside another element.</summary>
    public static IHtmlContent NativeWebOtpInputSlot<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebOtpInputSlotMarkup> configure)
    {
        var element = new NativeWebOtpInputSlotMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-otp-input-slot and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebOtpInputSlot, TModel> NativeWebOtpInputSlot<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebOtpInputSlotMarkup> configure)
    {
        var element = new NativeWebOtpInputSlotMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebOtpInputSlot>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
