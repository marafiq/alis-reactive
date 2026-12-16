#if NET48
using System.Web;
using System.Web.Mvc;

namespace Alis.Reactive.Fusion.FusionComponents;

internal static partial class FusionAnchor
{
    internal static IHtmlString Before(string elementId, IHtmlString markup)
    {
        var anchor = new TagBuilder("template");
        anchor.MergeAttribute(Marker, elementId);
        return new HtmlString(anchor.ToString(TagRenderMode.Normal) + markup.ToHtmlString());
    }
}
#endif
