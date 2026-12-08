#if NET10_0_OR_GREATER
using System;
using System.Collections.Generic;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;

namespace Alis.Reactive.Native.NativeComponents;

public static partial class NativeTextAreaHtml
{
    private static partial Rendered<NativeTextArea, TModel> MvcTextArea<TModel, TValue>(InputField<TModel, TValue> field, Dictionary<string, object> attributes)
    {
        var dateStart = DateStart(field);
        var area = dateStart is null ? field.Html.TextAreaFor(field.Member, attributes) : field.Html.TextArea(MvcExpression(field), dateStart, attributes);
        return field.Render<NativeTextArea>(area);
    }

    private static string MvcExpression<TModel, TValue>(InputField<TModel, TValue> field)
        => field.Html.ViewContext.HttpContext.RequestServices.GetRequiredService<ModelExpressionProvider>().GetExpressionText(field.Member);

    private static partial bool IsADayOrATime<TValue>() => typeof(TValue) == typeof(DateOnly) || typeof(TValue) == typeof(DateOnly?) || typeof(TValue) == typeof(TimeOnly) || typeof(TValue) == typeof(TimeOnly?);
}
#endif
