#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Charts;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a range navigator.
/// </summary>
public static partial class FusionRangeNavigatorHtml
{
    /// <summary>Renders a range navigator under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <remarks>A list handed to the builder's DataSource reaches the range navigator named as the app's JSON names its members, and a data source that is no list is refused where the view renders.</remarks>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the range navigator's element.</param>
    /// <param name="build">What the view sets on the range navigator.</param>
    /// <returns>The rendered range navigator, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionRangeNavigator, TModel> FusionRangeNavigator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<RangeNavigatorBuilder> build)
        => plan.Render<FusionRangeNavigator>(elementId, Built(plan, html.EJS().RangeNavigator(elementId), build).Render());
}
#endif
