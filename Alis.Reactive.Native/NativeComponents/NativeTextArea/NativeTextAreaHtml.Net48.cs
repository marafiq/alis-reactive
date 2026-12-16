#if NET48
using System.Collections.Generic;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.Native.NativeComponents;

public static partial class NativeTextAreaHtml
{
    private static partial Rendered<NativeTextArea, TModel> MvcTextArea<TModel, TValue>(InputField<TModel, TValue> field, Dictionary<string, object> attributes)
    {
        var dateStart = DateStart(field);
        var area = dateStart is null ? field.Html.TextAreaFor(field.Member, attributes) : field.Html.TextArea(ExpressionHelper.GetExpressionText(field.Member), dateStart, attributes);
        return field.Render<NativeTextArea>(area);
    }

    private static partial bool IsADayOrATime<TValue>() => false;
}
#endif
