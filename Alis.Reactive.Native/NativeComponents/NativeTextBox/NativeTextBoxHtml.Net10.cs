#if NET10_0_OR_GREATER
using System;
using System.Collections.Generic;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.Native.NativeComponents;

public static partial class NativeTextBoxHtml
{
    private static partial Rendered<NativeTextBox, TModel> MvcTextBox<TModel, TValue>(InputField<TModel, TValue> field, string? format, Dictionary<string, object> attributes)
        => field.Render<NativeTextBox>(field.Html.TextBoxFor(field.Member, format, attributes));

    private static partial bool IsADayOrATime<TValue>() => typeof(TValue) == typeof(DateOnly) || typeof(TValue) == typeof(DateOnly?) || typeof(TValue) == typeof(TimeOnly) || typeof(TValue) == typeof(TimeOnly?);
}
#endif
