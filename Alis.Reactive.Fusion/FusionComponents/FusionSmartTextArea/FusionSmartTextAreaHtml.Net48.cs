#if NET48
using System.Collections.Generic;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.Fusion.FusionComponents;

public static partial class FusionSmartTextAreaHtml
{
    private static partial string RequestToken<TModel, TValue>(InputField<TModel, TValue> field)
    {
        var context = field.Html.ViewContext.HttpContext;
        AntiForgery.GetTokens(context.Request.Cookies[AntiForgeryConfig.CookieName]?.Value, out var newCookie, out var formToken);
        if (newCookie is not null)
            context.Response.Cookies.Set(new HttpCookie(AntiForgeryConfig.CookieName, newCookie) { HttpOnly = true, Secure = AntiForgeryConfig.RequireSsl });
        return formToken;
    }

    private static partial Rendered<FusionSmartTextArea, TModel> Area<TModel, TValue>(InputField<TModel, TValue> field, Dictionary<string, string> attributes)
    {
        var area = new TagBuilder("textarea");
        foreach (var attribute in attributes) area.MergeAttribute(attribute.Key, attribute.Value);
        return field.Render<FusionSmartTextArea>(new HtmlString(area.ToString(TagRenderMode.Normal)));
    }
}
#endif
