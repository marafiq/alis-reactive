#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.BarcodeGenerator;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a barcode.
/// </summary>
public static class FusionBarcodeGeneratorHtml
{
    /// <summary>Renders a barcode under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the barcode's element.</param>
    /// <param name="build">What the view sets on the barcode.</param>
    /// <returns>The rendered barcode, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionBarcodeGenerator, TModel> FusionBarcodeGenerator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<BarcodeGeneratorBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var barcode = html.EJS().BarcodeGenerator(elementId);
        build(barcode);
        return plan.Render<FusionBarcodeGenerator>(elementId, barcode.Render());
    }
}
#endif
