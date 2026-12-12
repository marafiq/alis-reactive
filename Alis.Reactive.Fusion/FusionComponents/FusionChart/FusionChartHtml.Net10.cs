#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Charts;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a chart.
/// </summary>
public static partial class FusionChartHtml
{
    /// <summary>Renders a chart under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <remarks>A list handed to the builder's DataSource reaches the chart named as the app's JSON names its members, and a data source that is no list is refused where the view renders.</remarks>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the chart's element.</param>
    /// <param name="build">What the view sets on the chart.</param>
    /// <returns>The rendered chart, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionChart, TModel> FusionChart<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<ChartBuilder> build)
        => plan.Render<FusionChart>(elementId, Built(plan, html.EJS().Chart(elementId), build).Render());
}
#endif
