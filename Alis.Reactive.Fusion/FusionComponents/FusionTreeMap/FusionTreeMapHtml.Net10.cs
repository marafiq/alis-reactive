#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.TreeMap;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a tree map.
/// </summary>
public static partial class FusionTreeMapHtml
{
    /// <summary>Renders a tree map under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <remarks>A list handed to the builder's DataSource reaches the tree map named as the app's JSON names its members, and a data source that is no list is refused where the view renders.</remarks>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the tree map's element.</param>
    /// <param name="build">What the view sets on the tree map.</param>
    /// <returns>The rendered tree map, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionTreeMap, TModel> FusionTreeMap<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<TreeMapBuilder> build)
        => plan.Render<FusionTreeMap>(elementId, Built(plan, html.EJS().TreeMap(elementId), build).Render());
}
#endif
