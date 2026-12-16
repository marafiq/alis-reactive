#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.ImageEditor;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to an image editor.
/// </summary>
public static class FusionImageEditorHtml
{
    /// <summary>Renders an image editor under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the image editor's element.</param>
    /// <param name="build">What the view sets on the image editor.</param>
    /// <returns>The rendered query builder, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionImageEditor, TModel> FusionImageEditor<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<ImageEditorBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var editor = html.EJS().ImageEditor(elementId);
        build(editor);
        return plan.Render<FusionImageEditor>(elementId, editor.Render());
    }
}
#endif
