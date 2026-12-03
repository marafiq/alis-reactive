#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-token-input.</summary>
public sealed partial class NativeWebTokenInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTokenInputMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-token-input-editor.</summary>
public sealed partial class NativeWebTokenInputEditorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTokenInputEditorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-token-input-token.</summary>
public sealed partial class NativeWebTokenInputTokenMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTokenInputTokenMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-token-input-token-remove.</summary>
public sealed partial class NativeWebTokenInputTokenRemoveMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTokenInputTokenRemoveMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the token-input entry.</summary>
public static class NativeWebTokenInputElements
{
    /// <summary>Builds a ui-token-input for composition inside another element.</summary>
    public static IHtmlContent NativeWebTokenInput<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTokenInputMarkup> configure)
    {
        var element = new NativeWebTokenInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-token-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTokenInput, TModel> NativeWebTokenInput<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTokenInputMarkup> configure)
    {
        var element = new NativeWebTokenInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTokenInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-token-input-editor for composition inside another element.</summary>
    public static IHtmlContent NativeWebTokenInputEditor<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTokenInputEditorMarkup> configure)
    {
        var element = new NativeWebTokenInputEditorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-token-input-editor and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTokenInputEditor, TModel> NativeWebTokenInputEditor<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTokenInputEditorMarkup> configure)
    {
        var element = new NativeWebTokenInputEditorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTokenInputEditor>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-token-input-token for composition inside another element.</summary>
    public static IHtmlContent NativeWebTokenInputToken<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTokenInputTokenMarkup> configure)
    {
        var element = new NativeWebTokenInputTokenMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-token-input-token and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTokenInputToken, TModel> NativeWebTokenInputToken<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTokenInputTokenMarkup> configure)
    {
        var element = new NativeWebTokenInputTokenMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTokenInputToken>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-token-input-token-remove for composition inside another element.</summary>
    public static IHtmlContent NativeWebTokenInputTokenRemove<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTokenInputTokenRemoveMarkup> configure)
    {
        var element = new NativeWebTokenInputTokenRemoveMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-token-input-token-remove and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTokenInputTokenRemove, TModel> NativeWebTokenInputTokenRemove<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTokenInputTokenRemoveMarkup> configure)
    {
        var element = new NativeWebTokenInputTokenRemoveMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTokenInputTokenRemove>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Registers a typed callback for ui-token-input.</summary>
    public static Rendered<NativeWebTokenInput.ControllerEditorSubscribeListener, TModel> NativeWebTokenInputControllerEditorSubscribeListener<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => plan.Render<NativeWebTokenInput.ControllerEditorSubscribeListener>(id, FieldMarkup.Html(TextMarkup.Listener(id)));

    /// <summary>Registers a typed callback for ui-token-input.</summary>
    public static Rendered<NativeWebTokenInput.ControllerEditorSubmitListener, TModel> NativeWebTokenInputControllerEditorSubmitListener<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => plan.Render<NativeWebTokenInput.ControllerEditorSubmitListener>(id, FieldMarkup.Html(TextMarkup.Listener(id)));
}
#endif
