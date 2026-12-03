#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-field.</summary>
public sealed partial class NativeWebFieldMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebFieldMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-field-description.</summary>
public sealed partial class NativeWebFieldDescriptionMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebFieldDescriptionMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-field-error.</summary>
public sealed partial class NativeWebFieldErrorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebFieldErrorMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-field-group.</summary>
public sealed partial class NativeWebFieldGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebFieldGroupMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-field-label.</summary>
public sealed partial class NativeWebFieldLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebFieldLabelMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-field-legend.</summary>
public sealed partial class NativeWebFieldLegendMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebFieldLegendMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-field-set.</summary>
public sealed partial class NativeWebFieldSetMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebFieldSetMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the field entry.</summary>
public static class NativeWebFieldElements
{
    /// <summary>Builds a ui-field for composition inside another element.</summary>
    public static IHtmlString NativeWebField<TModel>(this HtmlHelper<TModel> html, Action<NativeWebFieldMarkup> configure)
    {
        var element = new NativeWebFieldMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-field and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebField, TModel> NativeWebField<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebFieldMarkup> configure)
    {
        var element = new NativeWebFieldMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebField>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-field-description for composition inside another element.</summary>
    public static IHtmlString NativeWebFieldDescription<TModel>(this HtmlHelper<TModel> html, Action<NativeWebFieldDescriptionMarkup> configure)
    {
        var element = new NativeWebFieldDescriptionMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-field-description and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebFieldDescription, TModel> NativeWebFieldDescription<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebFieldDescriptionMarkup> configure)
    {
        var element = new NativeWebFieldDescriptionMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebFieldDescription>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-field-error for composition inside another element.</summary>
    public static IHtmlString NativeWebFieldError<TModel>(this HtmlHelper<TModel> html, Action<NativeWebFieldErrorMarkup> configure)
    {
        var element = new NativeWebFieldErrorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-field-error and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebFieldError, TModel> NativeWebFieldError<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebFieldErrorMarkup> configure)
    {
        var element = new NativeWebFieldErrorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebFieldError>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-field-group for composition inside another element.</summary>
    public static IHtmlString NativeWebFieldGroup<TModel>(this HtmlHelper<TModel> html, Action<NativeWebFieldGroupMarkup> configure)
    {
        var element = new NativeWebFieldGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-field-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebFieldGroup, TModel> NativeWebFieldGroup<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebFieldGroupMarkup> configure)
    {
        var element = new NativeWebFieldGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebFieldGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-field-label for composition inside another element.</summary>
    public static IHtmlString NativeWebFieldLabel<TModel>(this HtmlHelper<TModel> html, Action<NativeWebFieldLabelMarkup> configure)
    {
        var element = new NativeWebFieldLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-field-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebFieldLabel, TModel> NativeWebFieldLabel<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebFieldLabelMarkup> configure)
    {
        var element = new NativeWebFieldLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebFieldLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-field-legend for composition inside another element.</summary>
    public static IHtmlString NativeWebFieldLegend<TModel>(this HtmlHelper<TModel> html, Action<NativeWebFieldLegendMarkup> configure)
    {
        var element = new NativeWebFieldLegendMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-field-legend and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebFieldLegend, TModel> NativeWebFieldLegend<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebFieldLegendMarkup> configure)
    {
        var element = new NativeWebFieldLegendMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebFieldLegend>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-field-set for composition inside another element.</summary>
    public static IHtmlString NativeWebFieldSet<TModel>(this HtmlHelper<TModel> html, Action<NativeWebFieldSetMarkup> configure)
    {
        var element = new NativeWebFieldSetMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-field-set and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebFieldSet, TModel> NativeWebFieldSet<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebFieldSetMarkup> configure)
    {
        var element = new NativeWebFieldSetMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebFieldSet>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
