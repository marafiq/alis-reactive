#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-select.</summary>
public sealed partial class NativeWebSelectMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-arrow.</summary>
public sealed partial class NativeWebSelectArrowMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectArrowMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-clear.</summary>
public sealed partial class NativeWebSelectClearMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectClearMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebSelectClearMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebSelectClearMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebSelectClearMarkup Button(IHtmlString content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-content.</summary>
public sealed partial class NativeWebSelectContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectContentMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-empty.</summary>
public sealed partial class NativeWebSelectEmptyMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectEmptyMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-group.</summary>
public sealed partial class NativeWebSelectGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectGroupMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-group-label.</summary>
public sealed partial class NativeWebSelectGroupLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectGroupLabelMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-input.</summary>
public sealed partial class NativeWebSelectInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectInputMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Input child used by this part.</summary>
    public NativeWebSelectInputMarkup Input(string label)
    {
        Markup.Child($"<input aria-label=\"{TextMarkup.Encode(label)}\" />");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-item.</summary>
public sealed partial class NativeWebSelectItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectItemMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-item-icon.</summary>
public sealed partial class NativeWebSelectItemIconMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectItemIconMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-item-indicator.</summary>
public sealed partial class NativeWebSelectItemIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectItemIndicatorMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-item-text.</summary>
public sealed partial class NativeWebSelectItemTextMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectItemTextMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-label.</summary>
public sealed partial class NativeWebSelectLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectLabelMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-list.</summary>
public sealed partial class NativeWebSelectListMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectListMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-select-all.</summary>
public sealed partial class NativeWebSelectSelectAllMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectSelectAllMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-separator.</summary>
public sealed partial class NativeWebSelectSeparatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectSeparatorMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-status.</summary>
public sealed partial class NativeWebSelectStatusMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectStatusMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-trigger.</summary>
public sealed partial class NativeWebSelectTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectTriggerMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebSelectTriggerMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebSelectTriggerMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebSelectTriggerMarkup Button(IHtmlString content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-value.</summary>
public sealed partial class NativeWebSelectValueMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectValueMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-select-value-icon.</summary>
public sealed partial class NativeWebSelectValueIconMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSelectValueIconMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the select entry.</summary>
public static class NativeWebSelectElements
{
    /// <summary>Builds a ui-select for composition inside another element.</summary>
    public static IHtmlString NativeWebSelect<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectMarkup> configure)
    {
        var element = new NativeWebSelectMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelect, TModel> NativeWebSelect<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectMarkup> configure)
    {
        var element = new NativeWebSelectMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelect>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-arrow for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectArrow<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectArrowMarkup> configure)
    {
        var element = new NativeWebSelectArrowMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-arrow and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectArrow, TModel> NativeWebSelectArrow<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectArrowMarkup> configure)
    {
        var element = new NativeWebSelectArrowMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectArrow>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-clear for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectClear<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectClearMarkup> configure)
    {
        var element = new NativeWebSelectClearMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-clear and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectClear, TModel> NativeWebSelectClear<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectClearMarkup> configure)
    {
        var element = new NativeWebSelectClearMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectClear>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-content for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectContent<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectContentMarkup> configure)
    {
        var element = new NativeWebSelectContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectContent, TModel> NativeWebSelectContent<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectContentMarkup> configure)
    {
        var element = new NativeWebSelectContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-empty for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectEmpty<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectEmptyMarkup> configure)
    {
        var element = new NativeWebSelectEmptyMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-empty and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectEmpty, TModel> NativeWebSelectEmpty<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectEmptyMarkup> configure)
    {
        var element = new NativeWebSelectEmptyMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectEmpty>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-group for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectGroup<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectGroupMarkup> configure)
    {
        var element = new NativeWebSelectGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectGroup, TModel> NativeWebSelectGroup<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectGroupMarkup> configure)
    {
        var element = new NativeWebSelectGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-group-label for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectGroupLabel<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectGroupLabelMarkup> configure)
    {
        var element = new NativeWebSelectGroupLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-group-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectGroupLabel, TModel> NativeWebSelectGroupLabel<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectGroupLabelMarkup> configure)
    {
        var element = new NativeWebSelectGroupLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectGroupLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-input for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectInput<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectInputMarkup> configure)
    {
        var element = new NativeWebSelectInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectInput, TModel> NativeWebSelectInput<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectInputMarkup> configure)
    {
        var element = new NativeWebSelectInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-item for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectItem<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectItemMarkup> configure)
    {
        var element = new NativeWebSelectItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectItem, TModel> NativeWebSelectItem<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectItemMarkup> configure)
    {
        var element = new NativeWebSelectItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-item-icon for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectItemIcon<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectItemIconMarkup> configure)
    {
        var element = new NativeWebSelectItemIconMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-item-icon and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectItemIcon, TModel> NativeWebSelectItemIcon<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectItemIconMarkup> configure)
    {
        var element = new NativeWebSelectItemIconMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectItemIcon>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-item-indicator for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectItemIndicator<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectItemIndicatorMarkup> configure)
    {
        var element = new NativeWebSelectItemIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-item-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectItemIndicator, TModel> NativeWebSelectItemIndicator<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectItemIndicatorMarkup> configure)
    {
        var element = new NativeWebSelectItemIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectItemIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-item-text for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectItemText<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectItemTextMarkup> configure)
    {
        var element = new NativeWebSelectItemTextMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-item-text and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectItemText, TModel> NativeWebSelectItemText<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectItemTextMarkup> configure)
    {
        var element = new NativeWebSelectItemTextMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectItemText>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-label for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectLabel<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectLabelMarkup> configure)
    {
        var element = new NativeWebSelectLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectLabel, TModel> NativeWebSelectLabel<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectLabelMarkup> configure)
    {
        var element = new NativeWebSelectLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-list for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectList<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectListMarkup> configure)
    {
        var element = new NativeWebSelectListMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-list and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectList, TModel> NativeWebSelectList<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectListMarkup> configure)
    {
        var element = new NativeWebSelectListMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectList>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-select-all for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectSelectAll<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectSelectAllMarkup> configure)
    {
        var element = new NativeWebSelectSelectAllMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-select-all and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectSelectAll, TModel> NativeWebSelectSelectAll<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectSelectAllMarkup> configure)
    {
        var element = new NativeWebSelectSelectAllMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectSelectAll>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-separator for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectSeparator<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectSeparatorMarkup> configure)
    {
        var element = new NativeWebSelectSeparatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-separator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectSeparator, TModel> NativeWebSelectSeparator<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectSeparatorMarkup> configure)
    {
        var element = new NativeWebSelectSeparatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectSeparator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-status for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectStatus<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectStatusMarkup> configure)
    {
        var element = new NativeWebSelectStatusMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-status and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectStatus, TModel> NativeWebSelectStatus<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectStatusMarkup> configure)
    {
        var element = new NativeWebSelectStatusMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectStatus>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-trigger for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectTrigger<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectTriggerMarkup> configure)
    {
        var element = new NativeWebSelectTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectTrigger, TModel> NativeWebSelectTrigger<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectTriggerMarkup> configure)
    {
        var element = new NativeWebSelectTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-value for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectValue<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectValueMarkup> configure)
    {
        var element = new NativeWebSelectValueMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-value and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectValue, TModel> NativeWebSelectValue<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectValueMarkup> configure)
    {
        var element = new NativeWebSelectValueMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectValue>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-select-value-icon for composition inside another element.</summary>
    public static IHtmlString NativeWebSelectValueIcon<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSelectValueIconMarkup> configure)
    {
        var element = new NativeWebSelectValueIconMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-select-value-icon and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSelectValueIcon, TModel> NativeWebSelectValueIcon<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSelectValueIconMarkup> configure)
    {
        var element = new NativeWebSelectValueIconMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSelectValueIcon>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
