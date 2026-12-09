using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Alis.Reactive.Schema;
using Alis.Reactive.TypeKnowledge;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Conditions;

/// <summary>
/// The tests a condition makes of whether a value is one of several or lies between two, each read in the browser
/// when its step runs.
/// </summary>
/// <remarks>
/// A value is one of the values when it equals one of them as <c>Eq</c> compares the two, so a date or a time is
/// never compared as its text, and a float or double the app's JSON writes as text is refused where the view renders,
/// as <c>Eq</c> refuses it. A source the page cannot read is neither in nor out, so neither <c>In</c> nor
/// <c>NotIn</c> holds over it, and a value that is null lies between no bounds.
/// </remarks>
public static class MembershipTests
{
    private const string Item = "item1";

    private static readonly JsonElement NoValues = JsonSerializer.SerializeToElement(Array.Empty<string>());

    /// <summary>Tests that the source's value equals one of the values.</summary>
    /// <param name="source">The source the test reads.</param>
    /// <param name="values">The values, each written in the form the source holds its value in.</param>
    /// <returns>A source that is true when the value equals one of them.</returns>
    public static TypedSource<bool> In<TValue>(this TypedSource<TValue> source, params TValue[] values)
        => Keys.IsDateOrTime<TValue>() || source.Form.Own is not null || IsADecimalWrittenAsText<TValue>(source.Form) ? AnyKeyEqual(source, values) : Included(source, values);

    /// <summary>Tests that the source's value equals one of the items a list holds when the condition runs, as <c>Any(item =&gt; item == value)</c> reads it.</summary>
    /// <param name="source">The source the test reads.</param>
    /// <param name="values">The source of the list.</param>
    /// <returns>A source that is true when the value equals one of the list's items.</returns>
    public static TypedSource<bool> In<TValue>(this TypedSource<TValue> source, ITypedSource<IReadOnlyList<TValue>> values) => AnyItemEqual(source, values);

    /// <summary>Tests that the source's value equals none of the values.</summary>
    /// <param name="source">The source the test reads.</param>
    /// <param name="values">The values, each written in the form the source holds its value in.</param>
    /// <returns>A source that is true when the value equals none of them.</returns>
    public static TypedSource<bool> NotIn<TValue>(this TypedSource<TValue> source, params TValue[] values) => source.In(values).Not();

    /// <summary>Tests that the source's value equals none of the items a list holds when the condition runs.</summary>
    /// <param name="source">The source the test reads.</param>
    /// <param name="values">The source of the list.</param>
    /// <returns>A source that is true when the value equals none of the list's items.</returns>
    public static TypedSource<bool> NotIn<TValue>(this TypedSource<TValue> source, ITypedSource<IReadOnlyList<TValue>> values) => source.In(values).Not();

    /// <summary>Tests that the source's value lies between two literals, both included.</summary>
    /// <param name="source">The source the test reads.</param>
    /// <param name="low">The lowest value that holds.</param>
    /// <param name="high">The highest value that holds.</param>
    /// <returns>A source that is true when the value is neither below the low nor above the high.</returns>
    public static TypedSource<bool> Between<TValue>(this TypedSource<TValue> source, TValue low, TValue high)
        where TValue : struct, IComparable<TValue>
        => source.Gte(low).And(source.Lte(high));

    /// <summary>Tests that the source's value lies between the values two other sources read, both included.</summary>
    /// <param name="source">The source the test reads.</param>
    /// <param name="low">The source of the lowest value that holds.</param>
    /// <param name="high">The source of the highest value that holds.</param>
    /// <returns>A source that is true when the value is neither below the low nor above the high.</returns>
    public static TypedSource<bool> Between<TValue>(this TypedSource<TValue> source, TypedSource<TValue> low, TypedSource<TValue> high)
        where TValue : struct, IComparable<TValue>
        => source.Gte(low).And(source.Lte(high));

    /// <summary>Tests that the source's value lies between two literals, both included; a source that holds null does not.</summary>
    /// <param name="source">The source the test reads.</param>
    /// <param name="low">The lowest value that holds.</param>
    /// <param name="high">The highest value that holds.</param>
    /// <returns>A source that is true when the value is neither below the low nor above the high.</returns>
    public static TypedSource<bool> Between<TValue>(this TypedSource<TValue?> source, TValue low, TValue high)
        where TValue : struct, IComparable<TValue>
        => source.Gte(low).And(source.Lte(high));

    /// <summary>Tests that the source's value lies between the values two other sources read, both included; a source that holds null does not.</summary>
    /// <param name="source">The source the test reads.</param>
    /// <param name="low">The source of the lowest value that holds.</param>
    /// <param name="high">The source of the highest value that holds.</param>
    /// <returns>A source that is true when the value is neither below the low nor above the high.</returns>
    public static TypedSource<bool> Between<TValue>(this TypedSource<TValue?> source, TypedSource<TValue?> low, TypedSource<TValue?> high)
        where TValue : struct, IComparable<TValue>
        => source.Gte(low).And(source.Lte(high));

    private static TypedSource<bool> Included<TValue>(TypedSource<TValue> source, TValue[] values)
    {
        var written = source.Form.Beside(values);
        var holdsAnObject = written.Value.EnumerateArray().Any(item => item.ValueKind is JsonValueKind.Object or JsonValueKind.Array);
        if (holdsAnObject) throw Comparisons.ComparesObjects();
        var aFractionWrittenAsText = ComparedTypes.IsBinaryFraction(typeof(TValue)) && written.Value.EnumerateArray().Any(item => item.ValueKind == JsonValueKind.String);
        if (aFractionWrittenAsText) throw Comparisons.ComparesAFractionWrittenAsText();
        return new Computed<bool>(new OpExpression(Operator.Includes, [written, source.Expression]), source.Form.Computed);
    }

    private static TypedSource<bool> AnyItemEqual<TValue>(TypedSource<TValue> source, ITypedSource<IReadOnlyList<TValue>> values)
    {
        Comparisons.RefuseTwoValuesWhereOneIsInItsOwnForm(source.Form);
        Comparisons.RefuseTwoValuesWhereOneIsInItsOwnForm(Sources.FormOf(values));
        if (!source.Form.WritesAsAScalar<TValue>()) throw Comparisons.ComparesObjects();
        var listsForm = Sources.FormOf(values);
        var byValue = IsADecimalWrittenAsText<TValue>(source.Form) || IsADecimalWrittenAsText<TValue>(listsForm);
        var aNumberWrittenAsText = IsANumberWrittenAsText<TValue>(source.Form) || IsANumberWrittenAsText<TValue>(listsForm);
        var inTheLiveForm = !byValue && (aNumberWrittenAsText || source.Form.MeetsInTheLiveForm(listsForm)) && !Keys.IsDateOrTime<TValue>();
        var held = inTheLiveForm ? source.Form.IntoLive<TValue>(source.Expression, Comparisons.ComparesAValueWrittenOtherwise) : source.Expression;
        var item = inTheLiveForm ? listsForm.IntoLive<TValue>(new RefExpression(Item), Comparisons.ComparesAValueWrittenOtherwise) : new RefExpression(Item);
        var value = Keys.Of<TValue>(held, source.Form);
        var itemEqualsTheValue = new FnExpression([Item], new OpExpression(byValue ? Operator.EqDecimal : Operator.Eq, [Keys.Of<TValue>(item, listsForm), value]));
        var anyItem = new CallExpression([new MemberStep("some")], PathMembers.RequiredIfHeld, Sources.Of(values), [itemEqualsTheValue]);
        var valueIsRead = new OpExpression(Operator.Eq, [value, value]);
        return new Computed<bool>(new OpExpression(Operator.Cond, [valueIsRead, anyItem, valueIsRead]), source.Form.Computed);
    }

    private static bool IsADecimalWrittenAsText<TValue>(HeldForm form) => ComparedTypes.IsDecimal(typeof(TValue)) && form.WritesItsNumberAsText(typeof(TValue));

    private static bool IsANumberWrittenAsText<TValue>(HeldForm form) => ComparedTypes.IsNumber(typeof(TValue)) && form.WritesItsNumberAsText(typeof(TValue));

    private static TypedSource<bool> AnyKeyEqual<TValue>(TypedSource<TValue> source, TValue[] values)
        => values.Length == 0 ? AmongNoValue(source) : values.Select(source.Eq).Aggregate(Comparisons.Or);

    private static TypedSource<bool> AmongNoValue<TValue>(TypedSource<TValue> source)
        => new Computed<bool>(new OpExpression(Operator.Includes, [new LitExpression(NoValues), source.Expression]), source.Form.Computed);
}
