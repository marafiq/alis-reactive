#if NET10_0_OR_GREATER
using System;
using System.Collections.Generic;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;

namespace Alis.Reactive.Fusion.FusionComponents;

public static partial class FusionSmartTextAreaHtml
{
    private static partial string RequestToken<TModel, TValue>(InputField<TModel, TValue> field)
    {
        var context = field.Html.ViewContext.HttpContext;
        return context.RequestServices.GetRequiredService<IAntiforgery>().GetAndStoreTokens(context).RequestToken
            ?? throw new InvalidOperationException("The host's antiforgery wrote no request token for this view; register MVC's antiforgery, as AddControllersWithViews does.");
    }

    private static partial Rendered<FusionSmartTextArea, TModel> Area<TModel, TValue>(InputField<TModel, TValue> field, Dictionary<string, string> attributes)
    {
        var area = new TagBuilder("textarea");
        foreach (var attribute in attributes) area.MergeAttribute(attribute.Key, attribute.Value);
        return field.Render<FusionSmartTextArea>(area);
    }
}
#endif
