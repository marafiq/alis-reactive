#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-file-input.</summary>
public sealed partial class NativeWebFileInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebFileInputMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-file-input-dropzone.</summary>
public sealed partial class NativeWebFileInputDropzoneMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebFileInputDropzoneMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-file-input-item.</summary>
public sealed partial class NativeWebFileInputItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebFileInputItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-file-input-item-remove.</summary>
public sealed partial class NativeWebFileInputItemRemoveMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebFileInputItemRemoveMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebFileInputItemRemoveMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebFileInputItemRemoveMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-file-input-list.</summary>
public sealed partial class NativeWebFileInputListMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebFileInputListMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Template child used by this part.</summary>
    public NativeWebFileInputListMarkup Template(IHtmlContent content)
    {
        Markup.Child($"<template>{FieldMarkup.Child(content)}</template>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-file-input-trigger.</summary>
public sealed partial class NativeWebFileInputTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebFileInputTriggerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebFileInputTriggerMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebFileInputTriggerMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>The Razor helpers for the file-input entry.</summary>
public static class NativeWebFileInputElements
{
    /// <summary>Builds a ui-file-input for composition inside another element.</summary>
    public static IHtmlContent NativeWebFileInput<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebFileInputMarkup> configure)
    {
        var element = new NativeWebFileInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-file-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebFileInput, TModel> NativeWebFileInput<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebFileInputMarkup> configure)
    {
        var element = new NativeWebFileInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebFileInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-file-input-dropzone for composition inside another element.</summary>
    public static IHtmlContent NativeWebFileInputDropzone<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebFileInputDropzoneMarkup> configure)
    {
        var element = new NativeWebFileInputDropzoneMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-file-input-dropzone and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebFileInputDropzone, TModel> NativeWebFileInputDropzone<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebFileInputDropzoneMarkup> configure)
    {
        var element = new NativeWebFileInputDropzoneMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebFileInputDropzone>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-file-input-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebFileInputItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebFileInputItemMarkup> configure)
    {
        var element = new NativeWebFileInputItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-file-input-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebFileInputItem, TModel> NativeWebFileInputItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebFileInputItemMarkup> configure)
    {
        var element = new NativeWebFileInputItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebFileInputItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-file-input-item-remove for composition inside another element.</summary>
    public static IHtmlContent NativeWebFileInputItemRemove<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebFileInputItemRemoveMarkup> configure)
    {
        var element = new NativeWebFileInputItemRemoveMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-file-input-item-remove and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebFileInputItemRemove, TModel> NativeWebFileInputItemRemove<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebFileInputItemRemoveMarkup> configure)
    {
        var element = new NativeWebFileInputItemRemoveMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebFileInputItemRemove>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-file-input-list for composition inside another element.</summary>
    public static IHtmlContent NativeWebFileInputList<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebFileInputListMarkup> configure)
    {
        var element = new NativeWebFileInputListMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-file-input-list and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebFileInputList, TModel> NativeWebFileInputList<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebFileInputListMarkup> configure)
    {
        var element = new NativeWebFileInputListMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebFileInputList>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-file-input-trigger for composition inside another element.</summary>
    public static IHtmlContent NativeWebFileInputTrigger<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebFileInputTriggerMarkup> configure)
    {
        var element = new NativeWebFileInputTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-file-input-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebFileInputTrigger, TModel> NativeWebFileInputTrigger<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebFileInputTriggerMarkup> configure)
    {
        var element = new NativeWebFileInputTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebFileInputTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
