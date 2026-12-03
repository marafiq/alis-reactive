#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-combobox.</summary>
public sealed partial class NativeWebComboboxMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-arrow.</summary>
public sealed partial class NativeWebComboboxArrowMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxArrowMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-chip.</summary>
public sealed partial class NativeWebComboboxChipMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxChipMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-chip-remove.</summary>
public sealed partial class NativeWebComboboxChipRemoveMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxChipRemoveMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-chips.</summary>
public sealed partial class NativeWebComboboxChipsMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxChipsMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-chips-overflow.</summary>
public sealed partial class NativeWebComboboxChipsOverflowMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxChipsOverflowMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-clear.</summary>
public sealed partial class NativeWebComboboxClearMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxClearMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-content.</summary>
public sealed partial class NativeWebComboboxContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxContentMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-create.</summary>
public sealed partial class NativeWebComboboxCreateMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxCreateMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-empty.</summary>
public sealed partial class NativeWebComboboxEmptyMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxEmptyMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-group.</summary>
public sealed partial class NativeWebComboboxGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-group-label.</summary>
public sealed partial class NativeWebComboboxGroupLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxGroupLabelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-input.</summary>
public sealed partial class NativeWebComboboxInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxInputMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Input child used by this part.</summary>
    public NativeWebComboboxInputMarkup Input(string label)
    {
        Markup.Child($"<input aria-label=\"{TextMarkup.Encode(label)}\" />");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-item.</summary>
public sealed partial class NativeWebComboboxItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-item-icon.</summary>
public sealed partial class NativeWebComboboxItemIconMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxItemIconMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-item-indicator.</summary>
public sealed partial class NativeWebComboboxItemIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxItemIndicatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-item-text.</summary>
public sealed partial class NativeWebComboboxItemTextMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxItemTextMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-label.</summary>
public sealed partial class NativeWebComboboxLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxLabelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-list.</summary>
public sealed partial class NativeWebComboboxListMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxListMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-select-all.</summary>
public sealed partial class NativeWebComboboxSelectAllMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxSelectAllMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-separator.</summary>
public sealed partial class NativeWebComboboxSeparatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxSeparatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-status.</summary>
public sealed partial class NativeWebComboboxStatusMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxStatusMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-trigger.</summary>
public sealed partial class NativeWebComboboxTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxTriggerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-combobox-value-icon.</summary>
public sealed partial class NativeWebComboboxValueIconMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebComboboxValueIconMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the combobox entry.</summary>
public static class NativeWebComboboxElements
{
    /// <summary>Builds a ui-combobox for composition inside another element.</summary>
    public static IHtmlContent NativeWebCombobox<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxMarkup> configure)
    {
        var element = new NativeWebComboboxMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCombobox, TModel> NativeWebCombobox<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxMarkup> configure)
    {
        var element = new NativeWebComboboxMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCombobox>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-arrow for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxArrow<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxArrowMarkup> configure)
    {
        var element = new NativeWebComboboxArrowMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-arrow and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxArrow, TModel> NativeWebComboboxArrow<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxArrowMarkup> configure)
    {
        var element = new NativeWebComboboxArrowMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxArrow>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-chip for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxChip<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxChipMarkup> configure)
    {
        var element = new NativeWebComboboxChipMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-chip and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxChip, TModel> NativeWebComboboxChip<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxChipMarkup> configure)
    {
        var element = new NativeWebComboboxChipMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxChip>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-chip-remove for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxChipRemove<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxChipRemoveMarkup> configure)
    {
        var element = new NativeWebComboboxChipRemoveMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-chip-remove and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxChipRemove, TModel> NativeWebComboboxChipRemove<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxChipRemoveMarkup> configure)
    {
        var element = new NativeWebComboboxChipRemoveMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxChipRemove>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-chips for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxChips<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxChipsMarkup> configure)
    {
        var element = new NativeWebComboboxChipsMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-chips and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxChips, TModel> NativeWebComboboxChips<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxChipsMarkup> configure)
    {
        var element = new NativeWebComboboxChipsMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxChips>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-chips-overflow for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxChipsOverflow<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxChipsOverflowMarkup> configure)
    {
        var element = new NativeWebComboboxChipsOverflowMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-chips-overflow and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxChipsOverflow, TModel> NativeWebComboboxChipsOverflow<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxChipsOverflowMarkup> configure)
    {
        var element = new NativeWebComboboxChipsOverflowMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxChipsOverflow>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-clear for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxClear<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxClearMarkup> configure)
    {
        var element = new NativeWebComboboxClearMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-clear and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxClear, TModel> NativeWebComboboxClear<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxClearMarkup> configure)
    {
        var element = new NativeWebComboboxClearMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxClear>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-content for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxContent<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxContentMarkup> configure)
    {
        var element = new NativeWebComboboxContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxContent, TModel> NativeWebComboboxContent<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxContentMarkup> configure)
    {
        var element = new NativeWebComboboxContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-create for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxCreate<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxCreateMarkup> configure)
    {
        var element = new NativeWebComboboxCreateMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-create and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxCreate, TModel> NativeWebComboboxCreate<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxCreateMarkup> configure)
    {
        var element = new NativeWebComboboxCreateMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxCreate>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-empty for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxEmpty<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxEmptyMarkup> configure)
    {
        var element = new NativeWebComboboxEmptyMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-empty and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxEmpty, TModel> NativeWebComboboxEmpty<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxEmptyMarkup> configure)
    {
        var element = new NativeWebComboboxEmptyMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxEmpty>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxGroupMarkup> configure)
    {
        var element = new NativeWebComboboxGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxGroup, TModel> NativeWebComboboxGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxGroupMarkup> configure)
    {
        var element = new NativeWebComboboxGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-group-label for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxGroupLabel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxGroupLabelMarkup> configure)
    {
        var element = new NativeWebComboboxGroupLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-group-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxGroupLabel, TModel> NativeWebComboboxGroupLabel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxGroupLabelMarkup> configure)
    {
        var element = new NativeWebComboboxGroupLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxGroupLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-input for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxInput<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxInputMarkup> configure)
    {
        var element = new NativeWebComboboxInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxInput, TModel> NativeWebComboboxInput<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxInputMarkup> configure)
    {
        var element = new NativeWebComboboxInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxItemMarkup> configure)
    {
        var element = new NativeWebComboboxItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxItem, TModel> NativeWebComboboxItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxItemMarkup> configure)
    {
        var element = new NativeWebComboboxItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-item-icon for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxItemIcon<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxItemIconMarkup> configure)
    {
        var element = new NativeWebComboboxItemIconMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-item-icon and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxItemIcon, TModel> NativeWebComboboxItemIcon<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxItemIconMarkup> configure)
    {
        var element = new NativeWebComboboxItemIconMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxItemIcon>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-item-indicator for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxItemIndicator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxItemIndicatorMarkup> configure)
    {
        var element = new NativeWebComboboxItemIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-item-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxItemIndicator, TModel> NativeWebComboboxItemIndicator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxItemIndicatorMarkup> configure)
    {
        var element = new NativeWebComboboxItemIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxItemIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-item-text for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxItemText<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxItemTextMarkup> configure)
    {
        var element = new NativeWebComboboxItemTextMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-item-text and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxItemText, TModel> NativeWebComboboxItemText<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxItemTextMarkup> configure)
    {
        var element = new NativeWebComboboxItemTextMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxItemText>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-label for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxLabel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxLabelMarkup> configure)
    {
        var element = new NativeWebComboboxLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxLabel, TModel> NativeWebComboboxLabel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxLabelMarkup> configure)
    {
        var element = new NativeWebComboboxLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-list for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxList<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxListMarkup> configure)
    {
        var element = new NativeWebComboboxListMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-list and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxList, TModel> NativeWebComboboxList<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxListMarkup> configure)
    {
        var element = new NativeWebComboboxListMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxList>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-select-all for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxSelectAll<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxSelectAllMarkup> configure)
    {
        var element = new NativeWebComboboxSelectAllMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-select-all and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxSelectAll, TModel> NativeWebComboboxSelectAll<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxSelectAllMarkup> configure)
    {
        var element = new NativeWebComboboxSelectAllMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxSelectAll>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-separator for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxSeparator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxSeparatorMarkup> configure)
    {
        var element = new NativeWebComboboxSeparatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-separator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxSeparator, TModel> NativeWebComboboxSeparator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxSeparatorMarkup> configure)
    {
        var element = new NativeWebComboboxSeparatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxSeparator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-status for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxStatus<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxStatusMarkup> configure)
    {
        var element = new NativeWebComboboxStatusMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-status and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxStatus, TModel> NativeWebComboboxStatus<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxStatusMarkup> configure)
    {
        var element = new NativeWebComboboxStatusMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxStatus>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-trigger for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxTrigger<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxTriggerMarkup> configure)
    {
        var element = new NativeWebComboboxTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxTrigger, TModel> NativeWebComboboxTrigger<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxTriggerMarkup> configure)
    {
        var element = new NativeWebComboboxTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-combobox-value-icon for composition inside another element.</summary>
    public static IHtmlContent NativeWebComboboxValueIcon<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebComboboxValueIconMarkup> configure)
    {
        var element = new NativeWebComboboxValueIconMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-combobox-value-icon and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebComboboxValueIcon, TModel> NativeWebComboboxValueIcon<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebComboboxValueIconMarkup> configure)
    {
        var element = new NativeWebComboboxValueIconMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebComboboxValueIcon>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Registers a promise with create and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebCombobox.CreateEventArgs>, TModel> NativeWebComboboxCreateWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebCombobox.CreateEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "create")));
}
#endif
