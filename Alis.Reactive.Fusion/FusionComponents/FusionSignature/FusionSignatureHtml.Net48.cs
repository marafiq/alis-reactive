#if NET48
using System;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Inputs;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a signature pad.
/// </summary>
public static class FusionSignatureHtml
{
    /// <summary>Renders a signature pad under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the signature pad's element.</param>
    /// <param name="build">What the view sets on the signature pad.</param>
    /// <returns>The rendered signature pad, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionSignature, TModel> FusionSignature<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<SignatureBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var pad = html.EJS().Signature(elementId);
        build(pad);
        return plan.Render<FusionSignature>(elementId, pad.Render());
    }
}
#endif
