#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.BarcodeGenerator;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a QR code.
/// </summary>
public static class FusionQRCodeGeneratorHtml
{
    /// <summary>Renders a QR code under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the QR code's element.</param>
    /// <param name="build">What the view sets on the QR code.</param>
    /// <returns>The rendered QR code, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionQRCodeGenerator, TModel> FusionQRCodeGenerator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<QRCodeGeneratorBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var code = html.EJS().QRCodeGenerator(elementId);
        build(code);
        return plan.Render<FusionQRCodeGenerator>(elementId, code.Render());
    }
}
#endif
