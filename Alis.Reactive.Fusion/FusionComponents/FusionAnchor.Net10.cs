#if NET10_0_OR_GREATER
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.Fusion.FusionComponents;

internal static partial class FusionAnchor
{
    internal static IHtmlContent Before(string elementId, IHtmlContent markup)
    {
        var anchor = new TagBuilder("template");
        anchor.MergeAttribute(Marker, elementId);
        var anchored = new HtmlContentBuilder();
        anchored.AppendHtml(anchor);
        anchored.AppendHtml(markup);
        return anchored;
    }
}
#endif
