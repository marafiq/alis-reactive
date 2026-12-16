#if NET10_0_OR_GREATER
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;

namespace Alis.Reactive.Native.NativeComponents;

public static partial class NativeHiddenFieldHtml
{
    /// <summary>Renders a hidden field for a member of the view's model, holding the member's value.</summary>
    /// <remarks>The field renders alone: no label, no required marker and no message element. A <see cref="DateTime"/> starts as ISO 8601 text without an offset, a <see cref="DateTimeOffset"/> as RFC 3339 text with its offset, and on .NET 10 a <c>DateOnly</c> as <c>yyyy-MM-dd</c> and a <c>TimeOnly</c> as <c>HH:mm:ss</c>, as System.Text.Json writes them.</remarks>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="member">The member the field binds, as a member path.</param>
    /// <returns>The rendered hidden field, which writes its markup where the view puts it.</returns>
    public static Rendered<NativeHiddenField, TModel> NativeHiddenField<TModel, TValue>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, Expression<Func<TModel, TValue>> member)
    {
        var field = html.InputField(plan, member, options => options.Hidden());
        var attributes = new Dictionary<string, object> { ["id"] = field.Id, ["data-native-hidden-field"] = "" };
        var dateStart = DateStart(field);
        var input = dateStart is null ? field.Html.HiddenFor(field.Member, attributes) : field.Html.Hidden(MvcExpression(field), dateStart, attributes);
        return field.Render<NativeHiddenField>(input);
    }

    private static partial string MvcExpression<TModel, TValue>(InputField<TModel, TValue> field)
        => field.Html.ViewContext.HttpContext.RequestServices.GetRequiredService<ModelExpressionProvider>().GetExpressionText(field.Member);

    private static partial bool IsADayOrATime<TValue>() => typeof(TValue) == typeof(DateOnly) || typeof(TValue) == typeof(DateOnly?) || typeof(TValue) == typeof(TimeOnly) || typeof(TValue) == typeof(TimeOnly?);
}
#endif
