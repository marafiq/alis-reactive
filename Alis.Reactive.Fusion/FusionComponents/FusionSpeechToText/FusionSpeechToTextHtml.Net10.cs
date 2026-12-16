#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Inputs;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a speech-to-text button.
/// </summary>
public static class FusionSpeechToTextHtml
{
    /// <summary>Renders a speech-to-text button under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the speech-to-text button's element.</param>
    /// <param name="build">What the view sets on the speech-to-text button.</param>
    /// <returns>The rendered speech-to-text button, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionSpeechToText, TModel> FusionSpeechToText<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<SpeechToTextBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var speechToText = html.EJS().SpeechToText(elementId);
        build(speechToText);
        return plan.Render<FusionSpeechToText>(elementId, speechToText.Render());
    }
}
#endif
