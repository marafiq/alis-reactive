#if NET10_0_OR_GREATER
using System;
using System.Collections.Generic;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.DropDowns;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The doors of a view to a list box.
/// </summary>
public static class FusionListBoxHtml
{
    /// <summary>Renders a list box under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <remarks>
    /// A list the view hands EJ2's DataSource reaches the box named as the app's JSON names it. Name every type argument:
    /// the model and the list the values of the selected items make.
    /// </remarks>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the box's element.</param>
    /// <param name="build">What the view sets on the box.</param>
    /// <returns>The rendered box, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionListBox<TValue>, TModel> FusionListBox<TModel, TValue>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<ListBoxBuilder> build)
        => Rendered<TModel, TValue>(plan, elementId, html.EJS().ListBox(elementId), build);

    /// <summary>Renders a list box under the id the view gives it over the items the view hands it.</summary>
    /// <remarks>
    /// The items reach the box named as the app's JSON names them. Name every type argument: the model, the list the
    /// values of the selected items make and the items' class.
    /// </remarks>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the box's element.</param>
    /// <param name="items">The items the box offers.</param>
    /// <param name="build">What the view sets on the box.</param>
    /// <returns>The rendered box, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionListBox<TValue>, TModel> FusionListBox<TModel, TValue, TItem>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, IReadOnlyList<TItem> items, Action<ListBoxBuilder> build)
        => Rendered<TModel, TValue>(plan, elementId, html.EJS().ListBox(elementId).DataSource(FusionData.AsWritten(plan.Json(items ?? throw new ArgumentNullException(nameof(items))))), build);

    private static Rendered<FusionListBox<TValue>, TModel> Rendered<TModel, TValue>(ReactivePlan<TModel> plan, string elementId, ListBoxBuilder list, Action<ListBoxBuilder> build)
    {
        (build ?? throw new ArgumentNullException(nameof(build)))(list);
        if (list.model.DataSource is { } items) list.model.DataSource = FusionData.AsWrittenIfAList(items, plan.Json);
        return plan.Render<FusionListBox<TValue>>(elementId, list.Render());
    }
}
#endif
