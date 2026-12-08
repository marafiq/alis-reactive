using System;
using System.Text.Json;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.Native.NativeComponents;

/// <summary>
/// The door of a view to a hidden field bound to a member of its model.
/// </summary>
public static partial class NativeHiddenFieldHtml
{
    private static string? DateStart<TModel, TValue>(InputField<TModel, TValue> field)
    {
        var startsAsWritten = typeof(TValue) == typeof(DateTime) || typeof(TValue) == typeof(DateTime?) || typeof(TValue) == typeof(DateTimeOffset) || typeof(TValue) == typeof(DateTimeOffset?) || IsADayOrATime<TValue>();
        return startsAsWritten ? JsonSerializer.Deserialize<string>(field.ValueJson) : null;
    }

    private static partial string MvcExpression<TModel, TValue>(InputField<TModel, TValue> field);

    private static partial bool IsADayOrATime<TValue>();
}
