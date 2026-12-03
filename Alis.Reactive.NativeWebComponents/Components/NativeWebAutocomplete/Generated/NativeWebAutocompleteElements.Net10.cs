#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-autocomplete.</summary>
public sealed partial class NativeWebAutocompleteMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-arrow.</summary>
public sealed partial class NativeWebAutocompleteArrowMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteArrowMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-clear.</summary>
public sealed partial class NativeWebAutocompleteClearMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteClearMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-content.</summary>
public sealed partial class NativeWebAutocompleteContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteContentMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-empty.</summary>
public sealed partial class NativeWebAutocompleteEmptyMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteEmptyMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-group.</summary>
public sealed partial class NativeWebAutocompleteGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-group-label.</summary>
public sealed partial class NativeWebAutocompleteGroupLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteGroupLabelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-input.</summary>
public sealed partial class NativeWebAutocompleteInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteInputMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Input child used by this part.</summary>
    public NativeWebAutocompleteInputMarkup Input(string label)
    {
        Markup.Child($"<input aria-label=\"{TextMarkup.Encode(label)}\" />");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-item.</summary>
public sealed partial class NativeWebAutocompleteItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-item-icon.</summary>
public sealed partial class NativeWebAutocompleteItemIconMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteItemIconMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-item-text.</summary>
public sealed partial class NativeWebAutocompleteItemTextMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteItemTextMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-label.</summary>
public sealed partial class NativeWebAutocompleteLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteLabelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-list.</summary>
public sealed partial class NativeWebAutocompleteListMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteListMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-separator.</summary>
public sealed partial class NativeWebAutocompleteSeparatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteSeparatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-status.</summary>
public sealed partial class NativeWebAutocompleteStatusMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteStatusMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-autocomplete-trigger.</summary>
public sealed partial class NativeWebAutocompleteTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAutocompleteTriggerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the autocomplete entry.</summary>
public static class NativeWebAutocompleteElements
{
    /// <summary>Builds a ui-autocomplete for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocomplete<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteMarkup> configure)
    {
        var element = new NativeWebAutocompleteMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocomplete, TModel> NativeWebAutocomplete<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteMarkup> configure)
    {
        var element = new NativeWebAutocompleteMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocomplete>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-arrow for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteArrow<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteArrowMarkup> configure)
    {
        var element = new NativeWebAutocompleteArrowMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-arrow and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteArrow, TModel> NativeWebAutocompleteArrow<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteArrowMarkup> configure)
    {
        var element = new NativeWebAutocompleteArrowMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteArrow>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-clear for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteClear<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteClearMarkup> configure)
    {
        var element = new NativeWebAutocompleteClearMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-clear and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteClear, TModel> NativeWebAutocompleteClear<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteClearMarkup> configure)
    {
        var element = new NativeWebAutocompleteClearMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteClear>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-content for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteContent<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteContentMarkup> configure)
    {
        var element = new NativeWebAutocompleteContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteContent, TModel> NativeWebAutocompleteContent<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteContentMarkup> configure)
    {
        var element = new NativeWebAutocompleteContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-empty for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteEmpty<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteEmptyMarkup> configure)
    {
        var element = new NativeWebAutocompleteEmptyMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-empty and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteEmpty, TModel> NativeWebAutocompleteEmpty<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteEmptyMarkup> configure)
    {
        var element = new NativeWebAutocompleteEmptyMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteEmpty>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteGroupMarkup> configure)
    {
        var element = new NativeWebAutocompleteGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteGroup, TModel> NativeWebAutocompleteGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteGroupMarkup> configure)
    {
        var element = new NativeWebAutocompleteGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-group-label for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteGroupLabel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteGroupLabelMarkup> configure)
    {
        var element = new NativeWebAutocompleteGroupLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-group-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteGroupLabel, TModel> NativeWebAutocompleteGroupLabel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteGroupLabelMarkup> configure)
    {
        var element = new NativeWebAutocompleteGroupLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteGroupLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-input for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteInput<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteInputMarkup> configure)
    {
        var element = new NativeWebAutocompleteInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteInput, TModel> NativeWebAutocompleteInput<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteInputMarkup> configure)
    {
        var element = new NativeWebAutocompleteInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteItemMarkup> configure)
    {
        var element = new NativeWebAutocompleteItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteItem, TModel> NativeWebAutocompleteItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteItemMarkup> configure)
    {
        var element = new NativeWebAutocompleteItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-item-icon for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteItemIcon<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteItemIconMarkup> configure)
    {
        var element = new NativeWebAutocompleteItemIconMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-item-icon and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteItemIcon, TModel> NativeWebAutocompleteItemIcon<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteItemIconMarkup> configure)
    {
        var element = new NativeWebAutocompleteItemIconMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteItemIcon>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-item-text for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteItemText<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteItemTextMarkup> configure)
    {
        var element = new NativeWebAutocompleteItemTextMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-item-text and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteItemText, TModel> NativeWebAutocompleteItemText<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteItemTextMarkup> configure)
    {
        var element = new NativeWebAutocompleteItemTextMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteItemText>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-label for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteLabel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteLabelMarkup> configure)
    {
        var element = new NativeWebAutocompleteLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteLabel, TModel> NativeWebAutocompleteLabel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteLabelMarkup> configure)
    {
        var element = new NativeWebAutocompleteLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-list for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteList<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteListMarkup> configure)
    {
        var element = new NativeWebAutocompleteListMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-list and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteList, TModel> NativeWebAutocompleteList<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteListMarkup> configure)
    {
        var element = new NativeWebAutocompleteListMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteList>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-separator for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteSeparator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteSeparatorMarkup> configure)
    {
        var element = new NativeWebAutocompleteSeparatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-separator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteSeparator, TModel> NativeWebAutocompleteSeparator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteSeparatorMarkup> configure)
    {
        var element = new NativeWebAutocompleteSeparatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteSeparator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-status for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteStatus<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteStatusMarkup> configure)
    {
        var element = new NativeWebAutocompleteStatusMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-status and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteStatus, TModel> NativeWebAutocompleteStatus<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteStatusMarkup> configure)
    {
        var element = new NativeWebAutocompleteStatusMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteStatus>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-autocomplete-trigger for composition inside another element.</summary>
    public static IHtmlContent NativeWebAutocompleteTrigger<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAutocompleteTriggerMarkup> configure)
    {
        var element = new NativeWebAutocompleteTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-autocomplete-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAutocompleteTrigger, TModel> NativeWebAutocompleteTrigger<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAutocompleteTriggerMarkup> configure)
    {
        var element = new NativeWebAutocompleteTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAutocompleteTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
