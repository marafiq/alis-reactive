using System;
using Alis.Reactive.Schema;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Conditions;

/// <summary>
/// A value chosen in the browser from two others: a fallback for a source that holds null, and one of two values
/// by a condition.
/// </summary>
/// <remarks>
/// The value chosen is a source, so it goes wherever a value goes: an element's text, a property, a request's
/// member, another comparison. Between a value the app's JSON wrote and one read from the page, the value chosen
/// is held as the page holds it, so an enum the app writes by name is its number; a date the view holds beside a
/// value read from the page is a date, as the page holds one.
/// </remarks>
public static class Choices
{
    /// <summary>Reads the source's value, or a literal when the source holds null or cannot be read.</summary>
    /// <param name="source">The source read first.</param>
    /// <param name="fallback">The value used in its place, written in the form the source holds its value in.</param>
    /// <returns>A source of the type without null.</returns>
    public static TypedSource<TValue> IfNull<TValue>(this TypedSource<TValue?> source, TValue fallback)
        where TValue : class
        => Chosen<TValue>(Operator.Coalesce, source.Form, source.Expression, source.Form.AsItHolds(fallback));

    /// <summary>Reads the source's value, or another source's when the first holds null or cannot be read.</summary>
    /// <remarks>The fallback is read only when it is needed, so a method it calls runs only then.</remarks>
    /// <param name="source">The source read first.</param>
    /// <param name="fallback">The source read in its place.</param>
    /// <returns>A source of the type without null.</returns>
    public static TypedSource<TValue> IfNull<TValue>(this TypedSource<TValue?> source, TypedSource<TValue> fallback)
        where TValue : class
        => Joined(Operator.Coalesce, [], source, fallback);

    /// <summary>Reads the source's value, or a literal when the source holds null or cannot be read.</summary>
    /// <param name="source">The source read first.</param>
    /// <param name="fallback">The value used in its place, written in the form the source holds its value in.</param>
    /// <returns>A source of the type without null.</returns>
    public static TypedSource<TValue> IfNull<TValue>(this TypedSource<TValue?> source, TValue fallback)
        where TValue : struct
        => Chosen<TValue>(Operator.Coalesce, source.Form, source.Expression, source.Form.AsItHolds(fallback));

    /// <summary>Reads the source's value, or another source's when the first holds null or cannot be read.</summary>
    /// <remarks>The fallback is read only when it is needed, so a method it calls runs only then.</remarks>
    /// <param name="source">The source read first.</param>
    /// <param name="fallback">The source read in its place.</param>
    /// <returns>A source of the type without null.</returns>
    public static TypedSource<TValue> IfNull<TValue>(this TypedSource<TValue?> source, TypedSource<TValue> fallback)
        where TValue : struct
        => Joined(Operator.Coalesce, [], source, fallback);

    /// <summary>Reads one literal when the condition is true and the other when it is false or cannot be read.</summary>
    /// <param name="test">The condition that chooses.</param>
    /// <param name="whenTrue">The value read when the condition is true.</param>
    /// <param name="whenFalse">The value read otherwise.</param>
    /// <returns>A source of the value chosen.</returns>
    public static TypedSource<TValue> Choose<TValue>(this TypedSource<bool> test, TValue whenTrue, TValue whenFalse) => Chosen<TValue>(Operator.Cond, test.Form.Computed, test.Expression, Held(test, whenTrue), Held(test, whenFalse));

    /// <summary>Reads one source when the condition is true and the other when it is false or cannot be read.</summary>
    /// <remarks>Only the source chosen is read, so a method the other calls does not run.</remarks>
    /// <param name="test">The condition that chooses.</param>
    /// <param name="whenTrue">The source read when the condition is true.</param>
    /// <param name="whenFalse">The source read otherwise.</param>
    /// <returns>A source of the value chosen.</returns>
    public static TypedSource<TValue> Choose<TValue>(this TypedSource<bool> test, TypedSource<TValue> whenTrue, TypedSource<TValue> whenFalse) => Joined(Operator.Cond, [test.Expression], whenTrue, whenFalse);

    /// <summary>Reads a literal when the condition is true and a source when it is false or cannot be read.</summary>
    /// <param name="test">The condition that chooses.</param>
    /// <param name="whenTrue">The value read when the condition is true, written in the form the source holds its value in.</param>
    /// <param name="whenFalse">The source read otherwise.</param>
    /// <returns>A source of the value chosen.</returns>
    public static TypedSource<TValue> Choose<TValue>(this TypedSource<bool> test, TValue whenTrue, TypedSource<TValue> whenFalse) => Chosen<TValue>(Operator.Cond, whenFalse.Form, test.Expression, whenFalse.Form.AsItHolds(whenTrue), whenFalse.Expression);

    /// <summary>Reads a source when the condition is true and a literal when it is false or cannot be read.</summary>
    /// <param name="test">The condition that chooses.</param>
    /// <param name="whenTrue">The source read when the condition is true.</param>
    /// <param name="whenFalse">The value read otherwise, written in the form the source holds its value in.</param>
    /// <returns>A source of the value chosen.</returns>
    public static TypedSource<TValue> Choose<TValue>(this TypedSource<bool> test, TypedSource<TValue> whenTrue, TValue whenFalse) => Chosen<TValue>(Operator.Cond, whenTrue.Form, test.Expression, whenTrue.Expression, whenTrue.Form.AsItHolds(whenFalse));

    private static Expression Held<TValue>(TypedSource<bool> test, TValue value)
    {
        if (value is IPlanSource)
            throw new InvalidOperationException("A choice takes a source as a value the view holds, since C# bound it to Choose's form for two values: name the type the sources read, as test.Choose<string?>(first, second), and each is read when the step runs.");
        return test.Form.Computed.AsItHolds(value);
    }

    private static TypedSource<TValue> Joined<TFirst, TValue>(Operator op, Expression[] leading, TypedSource<TFirst> first, TypedSource<TValue> second)
    {
        if (first.Form.WritesOtherwiseThan(second.Form) is { } own)
        {
            throw new InvalidOperationException(
                $"A choice joins '{own.Read}', which {own.Cause} writes unlike {own.BaseFormName}, with another value read from the page; choose between it and a value the view writes, or choose on the server.");
        }

        if (!first.Form.MeetsInTheLiveForm(second.Form)) return Chosen<TValue>(op, first.Form, [.. leading, first.Expression, second.Expression]);
        return Chosen<TValue>(op, first.Form.Computed, [.. leading, first.Form.IntoLive<TFirst>(first.Expression, JoinsAValueWrittenOtherwise), second.Form.IntoLive<TValue>(second.Expression, JoinsAValueWrittenOtherwise)]);
    }

    internal static string JoinsAValueWrittenOtherwise(string read, string? member) => member is null
        ? $"A choice joins '{read}', which the app's JSON converter writes unlike JavaScript's value, with another value read from the page; choose between it and a value the view writes, or choose on the server."
        : $"A choice joins '{read}', whose '{member}' the app's JSON converter writes unlike JavaScript's value, with another value read from the page; choose between it and a value the view writes, or choose on the server.";

    private static TypedSource<TValue> Chosen<TValue>(Operator op, HeldForm form, params Expression[] terms)
        => new Computed<TValue>(new OpExpression(op, terms), form);
}
