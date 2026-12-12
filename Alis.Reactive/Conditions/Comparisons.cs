using System;
using System.Linq;
using System.Text.Json;
using Alis.Reactive.Schema;
using Alis.Reactive.TypeKnowledge;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Conditions;

/// <summary>
/// The comparisons and the logic a condition is written with, each read in the browser when its step runs.
/// </summary>
/// <remarks>
/// A condition holds only when it is true. A comparison with a value the page cannot read, such as a member past
/// an object that is null, is neither true nor false, so neither <c>Eq</c> nor <c>NotEq</c> holds for it. Null is a
/// value: it equals null, differs from every other value, and is neither before nor after one. Two values, one the
/// app's JSON wrote and one read from the page, are compared as the page holds its value: an enum the app writes by
/// name meets the page's by its number. A number the app's JSON writes as text is compared with and ordered against
/// another source as its number, so -0 equals 0, and an ordering of it against a literal is refused where the view
/// renders. A decimal the app's JSON writes as text equals another by its value, so 1.0 equals 1.00, and an ordering
/// of it is refused where the view renders.
/// </remarks>
public static class Comparisons
{
    /// <summary>Tests that the source's value equals a literal.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The value it is compared with, written in the form the source holds its value in.</param>
    /// <returns>A source that is true when the two are equal.</returns>
    public static TypedSource<bool> Eq<TValue>(this TypedSource<TValue> left, TValue right) => Equal(Operator.Eq, left, right);

    /// <summary>Tests that two sources read equal values.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The source it is compared with.</param>
    /// <returns>A source that is true when the two are equal.</returns>
    public static TypedSource<bool> Eq<TValue>(this TypedSource<TValue> left, TypedSource<TValue> right) => Equal(Operator.Eq, left, right);

    /// <summary>Tests that the source's value differs from a literal.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The value it is compared with, written in the form the source holds its value in.</param>
    /// <returns>A source that is true when the two differ.</returns>
    public static TypedSource<bool> NotEq<TValue>(this TypedSource<TValue> left, TValue right) => Equal(Operator.Neq, left, right);

    /// <summary>Tests that two sources read different values.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The source it is compared with.</param>
    /// <returns>A source that is true when the two differ.</returns>
    public static TypedSource<bool> NotEq<TValue>(this TypedSource<TValue> left, TypedSource<TValue> right) => Equal(Operator.Neq, left, right);

    /// <summary>Tests that the source's value is greater than a literal.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The value it is compared with.</param>
    /// <returns>A source that is true when the source's value is the greater.</returns>
    public static TypedSource<bool> Gt<TValue>(this TypedSource<TValue> left, TValue right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue>(Operator.Gt, left.Expression, left.Form, right);

    /// <summary>Tests that the source's value is greater than another source's.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The source it is compared with.</param>
    /// <returns>A source that is true when the first value is the greater.</returns>
    public static TypedSource<bool> Gt<TValue>(this TypedSource<TValue> left, TypedSource<TValue> right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue, TValue>(Operator.Gt, left.Expression, right.Expression, left.Form, right.Form);

    /// <summary>Tests that the source's value is greater than a literal; a source that holds null is not.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The value it is compared with.</param>
    /// <returns>A source that is true when the source's value is the greater.</returns>
    public static TypedSource<bool> Gt<TValue>(this TypedSource<TValue?> left, TValue right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue>(Operator.Gt, left.Expression, left.Form, right);

    /// <summary>Tests that the source's value is greater than another source's; null is in no order with a value.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The source it is compared with.</param>
    /// <returns>A source that is true when the first value is the greater.</returns>
    public static TypedSource<bool> Gt<TValue>(this TypedSource<TValue?> left, TypedSource<TValue?> right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue, TValue?>(Operator.Gt, left.Expression, right.Expression, left.Form, right.Form);

    /// <summary>Tests that the source's value is greater than or equal to a literal.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The value it is compared with.</param>
    /// <returns>A source that is true when the source's value is the greater or the two are equal.</returns>
    public static TypedSource<bool> Gte<TValue>(this TypedSource<TValue> left, TValue right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue>(Operator.Gte, left.Expression, left.Form, right);

    /// <summary>Tests that the source's value is greater than or equal to another source's.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The source it is compared with.</param>
    /// <returns>A source that is true when the first value is the greater or the two are equal.</returns>
    public static TypedSource<bool> Gte<TValue>(this TypedSource<TValue> left, TypedSource<TValue> right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue, TValue>(Operator.Gte, left.Expression, right.Expression, left.Form, right.Form);

    /// <summary>Tests that the source's value is greater than or equal to a literal; a source that holds null is not.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The value it is compared with.</param>
    /// <returns>A source that is true when the source's value is the greater or the two are equal.</returns>
    public static TypedSource<bool> Gte<TValue>(this TypedSource<TValue?> left, TValue right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue>(Operator.Gte, left.Expression, left.Form, right);

    /// <summary>Tests that the source's value is greater than or equal to another source's; null is in no order with a value.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The source it is compared with.</param>
    /// <returns>A source that is true when the first value is the greater or the two are equal.</returns>
    public static TypedSource<bool> Gte<TValue>(this TypedSource<TValue?> left, TypedSource<TValue?> right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue, TValue?>(Operator.Gte, left.Expression, right.Expression, left.Form, right.Form);

    /// <summary>Tests that the source's value is less than a literal.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The value it is compared with.</param>
    /// <returns>A source that is true when the source's value is the lesser.</returns>
    public static TypedSource<bool> Lt<TValue>(this TypedSource<TValue> left, TValue right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue>(Operator.Lt, left.Expression, left.Form, right);

    /// <summary>Tests that the source's value is less than another source's.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The source it is compared with.</param>
    /// <returns>A source that is true when the first value is the lesser.</returns>
    public static TypedSource<bool> Lt<TValue>(this TypedSource<TValue> left, TypedSource<TValue> right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue, TValue>(Operator.Lt, left.Expression, right.Expression, left.Form, right.Form);

    /// <summary>Tests that the source's value is less than a literal; a source that holds null is not.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The value it is compared with.</param>
    /// <returns>A source that is true when the source's value is the lesser.</returns>
    public static TypedSource<bool> Lt<TValue>(this TypedSource<TValue?> left, TValue right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue>(Operator.Lt, left.Expression, left.Form, right);

    /// <summary>Tests that the source's value is less than another source's; null is in no order with a value.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The source it is compared with.</param>
    /// <returns>A source that is true when the first value is the lesser.</returns>
    public static TypedSource<bool> Lt<TValue>(this TypedSource<TValue?> left, TypedSource<TValue?> right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue, TValue?>(Operator.Lt, left.Expression, right.Expression, left.Form, right.Form);

    /// <summary>Tests that the source's value is less than or equal to a literal.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The value it is compared with.</param>
    /// <returns>A source that is true when the source's value is the lesser or the two are equal.</returns>
    public static TypedSource<bool> Lte<TValue>(this TypedSource<TValue> left, TValue right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue>(Operator.Lte, left.Expression, left.Form, right);

    /// <summary>Tests that the source's value is less than or equal to another source's.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The source it is compared with.</param>
    /// <returns>A source that is true when the first value is the lesser or the two are equal.</returns>
    public static TypedSource<bool> Lte<TValue>(this TypedSource<TValue> left, TypedSource<TValue> right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue, TValue>(Operator.Lte, left.Expression, right.Expression, left.Form, right.Form);

    /// <summary>Tests that the source's value is less than or equal to a literal; a source that holds null is not.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The value it is compared with.</param>
    /// <returns>A source that is true when the source's value is the lesser or the two are equal.</returns>
    public static TypedSource<bool> Lte<TValue>(this TypedSource<TValue?> left, TValue right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue>(Operator.Lte, left.Expression, left.Form, right);

    /// <summary>Tests that the source's value is less than or equal to another source's; null is in no order with a value.</summary>
    /// <param name="left">The source the comparison tests.</param>
    /// <param name="right">The source it is compared with.</param>
    /// <returns>A source that is true when the first value is the lesser or the two are equal.</returns>
    public static TypedSource<bool> Lte<TValue>(this TypedSource<TValue?> left, TypedSource<TValue?> right)
        where TValue : struct, IComparable<TValue>
        => Ordered<TValue, TValue?>(Operator.Lte, left.Expression, right.Expression, left.Form, right.Form);

    /// <summary>Tests that both conditions are true.</summary>
    /// <remarks>
    /// The second condition is read only when the first is not false, so a method it calls runs only then. The
    /// result is false when either is false, and is neither true nor false when one cannot be read and the other
    /// is not false.
    /// </remarks>
    /// <param name="left">The first condition.</param>
    /// <param name="right">The condition read when the first is not false.</param>
    /// <returns>A source that is true when both are true.</returns>
    public static TypedSource<bool> And(this TypedSource<bool> left, TypedSource<bool> right) => Joined(Operator.And, left, right);

    /// <summary>Tests that either condition is true.</summary>
    /// <remarks>
    /// The second condition is read only when the first is not true, so a method it calls runs only then. The
    /// result is false when both are false, and is neither true nor false when one cannot be read and the other
    /// is not true.
    /// </remarks>
    /// <param name="left">The first condition.</param>
    /// <param name="right">The condition read when the first is not true.</param>
    /// <returns>A source that is true when either is true.</returns>
    public static TypedSource<bool> Or(this TypedSource<bool> left, TypedSource<bool> right) => Joined(Operator.Or, left, right);

    /// <summary>Tests that the condition is false.</summary>
    /// <remarks>A condition that cannot be read stays neither true nor false, so its opposite does not hold either.</remarks>
    /// <returns>A source that is true when the condition is false.</returns>
    public static TypedSource<bool> Not(this TypedSource<bool> condition) => new Computed<bool>(new OpExpression(Operator.Not, [condition.Expression]), condition.Form.Computed);

    private static readonly Type[] Orderable =
    [
        typeof(byte), typeof(sbyte), typeof(short), typeof(ushort), typeof(int), typeof(uint), typeof(long), typeof(ulong),
        typeof(float), typeof(double), typeof(decimal), typeof(char),
    ];

    private static TypedSource<bool> Equal<TValue>(Operator op, TypedSource<TValue> left, TValue right)
    {
        if (left.Form.Own is { } own) return EqualInItsOwnForm(op, left, right, own);
        var written = left.Form.Beside(right);
        var writtenAsAnObject = written.Value.ValueKind is JsonValueKind.Object or JsonValueKind.Array;
        if (writtenAsAnObject) throw ComparesObjects();
        RefuseAFractionWrittenAsText<TValue>(written);
        if (IsADecimalWrittenAsText<TValue>(written)) return EqualByValue(op, left, written);
        return Compared<TValue>(op, left, written, left.Form);
    }

    private static TypedSource<bool> Equal<TValue>(Operator op, TypedSource<TValue> left, TypedSource<TValue> right)
    {
        RefuseTwoValuesWhereOneIsInItsOwnForm(left.Form);
        RefuseTwoValuesWhereOneIsInItsOwnForm(right.Form);
        if (!left.Form.WritesAsAScalar<TValue>()) throw ComparesObjects();
        var aNumberWrittenAsText = ComparedTypes.IsNumber(typeof(TValue)) && (left.Form.WritesItsNumberAsText(typeof(TValue)) || right.Form.WritesItsNumberAsText(typeof(TValue)));
        if (aNumberWrittenAsText && ComparedTypes.IsDecimal(typeof(TValue))) return EqualByValue(op, left, right.Expression);
        var inTheLiveForm = (aNumberWrittenAsText || left.Form.MeetsInTheLiveForm(right.Form)) && !Keys.IsDateOrTime<TValue>();
        if (!inTheLiveForm) return Compared<TValue>(op, left, right.Expression, right.Form);
        return new Computed<bool>(new OpExpression(op, [left.Form.IntoLive<TValue>(left.Expression, ComparesAValueWrittenOtherwise), right.Form.IntoLive<TValue>(right.Expression, ComparesAValueWrittenOtherwise)]), left.Form.Computed);
    }

    private static TypedSource<bool> EqualInItsOwnForm<TValue>(Operator op, TypedSource<TValue> left, TValue right, HeldForm.OwnWriting own)
    {
        if (!left.Form.Computed.WritesAsAScalar<TValue>())
            throw new InvalidOperationException($"A condition compares '{own.Read}', which {own.Cause} writes unlike {left.Form.BaseFormName}, and .NET compares the object it holds; compare it on the server.");
        if (Keys.IsDateOrTime<TValue>())
            throw new InvalidOperationException("A condition compares a date or a time its own converter writes, whose text the converter decides; compare it on the server.");
        var written = left.Form.Beside(right);
        RefuseAFractionWrittenAsText<TValue>(written);
        var decimalText = IsADecimalWrittenAsText<TValue>(written);
        if (decimalText && own.Member.HasItsOwnConverter)
            throw new InvalidOperationException("A condition compares a decimal its own converter writes as text, whose text the converter decides; compare it on the server.");
        if (!decimalText) return new Computed<bool>(new OpExpression(op, [left.Expression, written]), left.Form.Computed);
        return EqualByValue(op, left, written);
    }

    private static void RefuseAFractionWrittenAsText<TValue>(LitExpression written)
    {
        var fractionWrittenAsText = written.Value.ValueKind == JsonValueKind.String && ComparedTypes.IsBinaryFraction(typeof(TValue));
        if (fractionWrittenAsText) throw ComparesAFractionWrittenAsText();
    }

    internal static InvalidOperationException ComparesAFractionWrittenAsText()
        => new("A condition compares a float or double the JSON writes as text, whose text does not equal as the number does, as -0 and 0 or NaN and NaN; compare it on the server.");

    private static bool IsADecimalWrittenAsText<TValue>(LitExpression written)
        => written.Value.ValueKind == JsonValueKind.String && ComparedTypes.IsDecimal(typeof(TValue));

    private static TypedSource<bool> EqualByValue<TValue>(Operator op, TypedSource<TValue> left, Expression right)
    {
        var equal = new OpExpression(Operator.EqDecimal, [left.Expression, right]);
        return new Computed<bool>(op == Operator.Eq ? equal : new OpExpression(Operator.Not, [equal]), left.Form.Computed);
    }

    internal static string ComparesAValueWrittenOtherwise(string read, string? member)
        => $"A condition compares two values, and the app's JSON converter writes '{member ?? read}' unlike JavaScript's value, so the browser does not compare them as .NET does; compare them on the server.";

    private static string OrdersAValueWrittenOtherwise(string read, string? member)
        => $"A condition orders '{member ?? read}', which the app's JSON converter writes unlike JavaScript's value, so the browser does not order it as .NET does; order it on the server.";

    internal static void RefuseTwoValuesWhereOneIsInItsOwnForm(HeldForm form)
    {
        if (form.Own is not { } own) return;
        throw new InvalidOperationException(
            $"A condition compares two values, and {own.Cause} writes '{own.Read}' unlike {form.BaseFormName}, so the browser does not compare them as .NET does; compare them on the server.");
    }

    private static void RefuseAnOrderingInItsOwnForm(HeldForm form)
    {
        if (form.Own is not { } own) return;
        throw new InvalidOperationException(
            $"A condition orders '{own.Read}', which {own.Cause} writes unlike {form.BaseFormName}, so the browser does not order it as .NET does; order it on the server.");
    }

    private static TypedSource<bool> Compared<TValue>(Operator op, TypedSource<TValue> left, Expression right, HeldForm rightsForm)
        => new Computed<bool>(new OpExpression(op, [Keys.Of<TValue>(left.Expression, left.Form), Keys.Of<TValue>(right, rightsForm)]), left.Form.Computed);

    private static TypedSource<bool> Ordered<TOrdered>(Operator op, Expression left, HeldForm form, TOrdered right)
    {
        var written = form.Beside(right);
        var orderedAsText = form.Own is null && written.Value.ValueKind == JsonValueKind.String && ComparedTypes.IsNumber(typeof(TOrdered));
        if (orderedAsText) throw OrdersAValueWrittenAsText<TOrdered>();
        return Ordered<TOrdered, TOrdered>(op, left, written, form, form);
    }

    private static TypedSource<bool> Ordered<TOrdered, THeld>(Operator op, Expression left, Expression right, HeldForm form, HeldForm partnersForm)
    {
        RefuseAnOrderingInItsOwnForm(partnersForm);
        RefuseAnOrderingInItsOwnForm(form);
        var browserOrdersAsDotNet = Orderable.Contains(typeof(TOrdered)) || Keys.IsDateOrTime<TOrdered>();
        if (!browserOrdersAsDotNet)
            throw new InvalidOperationException("A condition orders values the browser cannot order as .NET does; order numbers, a char, or a date or a time, or order on the server.");
        var leftAsANumber = AsANumber<TOrdered, THeld>(left, form);
        var rightAsANumber = AsANumber<TOrdered, THeld>(right, partnersForm);
        var aDecimalWrittenAsText = ComparedTypes.IsDecimal(typeof(TOrdered)) && (WritesItsNumberAsText<TOrdered>(form) || WritesItsNumberAsText<TOrdered>(partnersForm));
        if (aDecimalWrittenAsText) throw OrdersAValueWrittenAsText<TOrdered>();
        return new Computed<bool>(new OpExpression(op, [Keys.Of<TOrdered>(leftAsANumber, form), Keys.Of<TOrdered>(rightAsANumber, partnersForm)]), form.Computed);
    }

    private static InvalidOperationException OrdersAValueWrittenAsText<TOrdered>()
    {
        var cure = ComparedTypes.IsBinaryFraction(typeof(TOrdered)) ? "order it on the server." : "compare it with Eq or NotEq, or order on the server.";
        return new("A condition orders a value the app's JSON writes as text, which does not order as the value does in .NET; " + cure);
    }

    private static bool WritesItsNumberAsText<TOrdered>(HeldForm form) => ComparedTypes.IsNumber(typeof(TOrdered)) && form.Beside(default(TOrdered)).Value.ValueKind == JsonValueKind.String;

    private static Expression AsANumber<TOrdered, THeld>(Expression held, HeldForm form)
        => WritesItsNumberAsText<TOrdered>(form) ? form.IntoLive<THeld>(held, OrdersAValueWrittenOtherwise) : held;

    private static TypedSource<bool> Joined(Operator op, TypedSource<bool> left, TypedSource<bool> right)
        => new Computed<bool>(new OpExpression(op, [left.Expression, right.Expression]), left.Form.Computed);

    internal static InvalidOperationException ComparesObjects()
        => new("A condition compares objects, and the browser compares objects by reference; compare a member of each.");
}
