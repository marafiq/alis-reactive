using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.Analyzers.ArrayLambdas;

internal enum Refusal
{
    NoBrowserForm,
    ComparesByTheCulture,
    OrdersWhatTheBrowserCannot,
    Narrows,
    ConvertsByTheAppsConversion,
    CastsADecimal,
    CoalescesByTheAppsConversion,
    ReadsACharAsItsNumber,
    WidensAFloat,
}

internal sealed class Refused
{
    internal Refused(Refusal refusal, IOperation at)
    {
        Refusal = refusal;
        At = at;
    }

    internal Refusal Refusal { get; }

    internal IOperation At { get; }
}

internal sealed class Step
{
    internal Step(ITypeSymbol? from, ITypeSymbol? to, bool userDefined)
    {
        From = from;
        To = to;
        UserDefined = userDefined;
    }

    internal ITypeSymbol? From { get; }

    internal ITypeSymbol? To { get; }

    internal bool UserDefined { get; }
}

internal sealed class ItemLambdaWalk
{
    private const int Receiver = 0;
    private const int Looked = 1;
    private const int Pattern = 1;
    private const int Passed = 2;

    private readonly TranslatedCalls _table;
    private readonly ImmutableHashSet<IParameterSymbol> _items;
    private readonly List<Refused> _refused;

    private ItemLambdaWalk(TranslatedCalls table, ImmutableHashSet<IParameterSymbol> items, List<Refused> refused)
    {
        _table = table;
        _items = items;
        _refused = refused;
    }

    internal static IReadOnlyList<Refused> Of(IAnonymousFunctionOperation lambda, TranslatedCalls table)
    {
        var refused = new List<Refused>();
        new ItemLambdaWalk(table, ImmutableHashSet.Create<IParameterSymbol>(SymbolEqualityComparer.Default), refused).Inner(lambda);
        return refused;
    }

    internal static IOperation? ReturnedBy(IAnonymousFunctionOperation lambda)
        => lambda.Body.Operations.Length == 1 && lambda.Body.Operations[0] is IReturnOperation { ReturnedValue: { } returned } ? returned : null;

    internal static IAnonymousFunctionOperation? LambdaIn(IOperation? value)
    {
        var held = value;
        while (held is IDelegateCreationOperation or IConversionOperation)
            held = held is IDelegateCreationOperation created ? created.Target : ((IConversionOperation)held).Operand;
        return held as IAnonymousFunctionOperation;
    }

    private void Inner(IAnonymousFunctionOperation lambda)
    {
        var items = _items.Union(lambda.Symbol.Parameters);
        if (ReturnedBy(lambda) is { } body) new ItemLambdaWalk(_table, items, _refused).Term(body);
    }

    private void Term(IOperation node)
    {
        switch (node)
        {
            case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } both:
                Term(both.LeftOperand);
                Term(both.RightOperand);
                return;
            case IBinaryOperation comparison when Compares(comparison.OperatorKind):
                Compared(comparison);
                return;
            case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, Type.SpecialType: SpecialType.System_Boolean } negation:
                Term(negation.Operand);
                return;
            default:
                Read(node);
                return;
        }
    }

    private void Read(IOperation node)
    {
        var character = CharReadAsItsNumber(node);
        if (character is not null) Refuse(Refusal.ReadsACharAsItsNumber, character);
        if (Unconverted(node) is not { } read || character is not null || !ReadsAnItem(read)) return;
        if (_table.Of(read) is { } translation)
        {
            Translated(read, translation);
            return;
        }

        switch (read)
        {
            case IPropertyReferenceOperation { Property.Name: "Length", Instance: { Type: IArrayTypeSymbol { IsSZArray: true } } array }:
                Read(array);
                return;
            case IConversionOperation takesTheValue:
                Read(takesTheValue.Operand);
                return;
            case ICoalesceOperation coalesce:
                Coalesced(coalesce);
                return;
            case IConditionalOperation { WhenFalse: { } whenFalse } choice:
                Term(choice.Condition);
                Term(choice.WhenTrue);
                Term(whenFalse);
                return;
            case IParameterReferenceOperation:
                return;
            case IPropertyReferenceOperation { Property.IsIndexer: false } or IFieldReferenceOperation when !RootedAtAnItem(read):
                Refuse(Refusal.NoBrowserForm, read);
                return;
            case IPropertyReferenceOperation { Property.IsIndexer: false } or IFieldReferenceOperation:
                return;
            default:
                Refuse(Refusal.NoBrowserForm, read);
                return;
        }
    }

    private bool RootedAtAnItem(IOperation member)
    {
        var node = member;
        while (node is IMemberReferenceOperation { Instance: { } holder } and (IPropertyReferenceOperation { Property.IsIndexer: false } or IFieldReferenceOperation)) node = holder;
        return node is IParameterReferenceOperation reference && _items.Contains(reference.Parameter);
    }

    private void Translated(IOperation read, Translation translation)
    {
        var operands = OperandsOf(read);
        switch (translation)
        {
            case Translation.ByTheCulture:
                Refuse(Refusal.ComparesByTheCulture, read);
                return;
            case Translation.Trimmed when !PassesNoCharacters(operands[1]):
            case Translation.Ordinal when ReadsAnItem(operands[Passed]):
            case Translation.Matched when operands.Count > Passed && ReadsAnItem(operands[Passed]):
                Refuse(Refusal.NoBrowserForm, read);
                return;
            case Translation.Trimmed:
                Term(operands[Receiver]);
                return;
            case Translation.Ordinal:
                Term(operands[Receiver]);
                Term(operands[1]);
                return;
            case Translation.Matched:
                if (!ReadsAnItem(operands[Pattern])) Term(operands[Receiver]);
                return;
            case Translation.OverItsItems:
                Term(operands[Receiver]);
                if (LambdaIn(operands[1]) is { } inner) Inner(inner);
                return;
            case Translation.Lookup:
                Lookup(operands);
                return;
            default:
                foreach (var operand in operands) Term(operand);
                return;
        }
    }

    private void Lookup(IReadOnlyList<IOperation> operands)
    {
        var comparerIsTheDefault = operands.Count <= Passed || operands[Passed] is { ConstantValue: { HasValue: true, Value: null } };
        if (!comparerIsTheDefault) return;
        var values = Held(operands[Receiver]);
        if (values.Type?.SpecialType == SpecialType.System_String)
        {
            Term(values);
            Term(operands[Looked]);
            return;
        }

        if (!ReadsAnItem(values)) Term(operands[Looked]);
    }

    private void Compared(IBinaryOperation comparison)
    {
        if (Unconverted(comparison.LeftOperand) is not { } left || Unconverted(comparison.RightOperand) is not { } right) return;
        var leftReadsAnItem = ReadsAnItem(left);
        var rightReadsAnItem = ReadsAnItem(right);
        if (!leftReadsAnItem && !rightReadsAnItem) return;
        if (leftReadsAnItem && rightReadsAnItem)
        {
            if (ComparedTypes.IsChar(left.Type) != ComparedTypes.IsChar(right.Type))
            {
                Refuse(Refusal.ReadsACharAsItsNumber, ComparedTypes.IsChar(left.Type) ? left : right);
                return;
            }

            if (Orders(comparison.OperatorKind) && !Orderable(left.Type, right.Type))
            {
                Refuse(Refusal.OrdersWhatTheBrowserCannot, comparison);
                return;
            }

            Term(left);
            Term(right);
            return;
        }

        var member = leftReadsAnItem ? left : right;
        var held = leftReadsAnItem ? right : left;
        var aCharBesideANumberOtherThanAnInt = ComparedTypes.IsChar(member.Type) && ComparedTypes.IsNumber(held.Type) && !ComparedTypes.IsInt(held.Type);
        if (aCharBesideANumberOtherThanAnInt)
        {
            Refuse(Refusal.ReadsACharAsItsNumber, member);
            return;
        }

        Read(member);
    }

    private void Coalesced(ICoalesceOperation coalesce)
    {
        if (coalesce.ValueConversion.IsUserDefined)
        {
            Refuse(Refusal.CoalescesByTheAppsConversion, coalesce);
            return;
        }

        if (ComparedTypes.WidensAFloat(coalesce.Value.Type, coalesce.Type))
        {
            Refuse(Refusal.WidensAFloat, coalesce.Value);
            return;
        }

        Term(coalesce.Value);
        Term(coalesce.WhenNull);
    }

    private IOperation? Unconverted(IOperation node)
    {
        while (node is IConversionOperation conversion && !IsFolded(conversion))
        {
            foreach (var step in StepsOf(conversion))
            {
                if (ComparedTypes.Narrows(step.From, step.To))
                {
                    Refuse(Refusal.Narrows, conversion);
                    return null;
                }

                if (ConvertedUnlikeTheBrowser(step) is { } refusal)
                {
                    Refuse(refusal, conversion.Operand);
                    return null;
                }
            }

            if (ComparedTypes.WidensAFloat(conversion.Operand.Type, conversion.Type))
            {
                Refuse(Refusal.WidensAFloat, conversion.Operand);
                return null;
            }

            if (TakesTheValue(conversion) && ReadsAnItem(conversion.Operand)) return conversion;
            node = conversion.Operand;
        }

        return node;
    }

    private static IEnumerable<Step> StepsOf(IConversionOperation conversion)
    {
        if (conversion.Conversion is not { IsUserDefined: true, MethodSymbol: { Parameters.Length: 1 } declared })
        {
            foreach (var step in ThroughAnEnumsNumber(conversion.Operand.Type, conversion.Type)) yield return step;
            yield break;
        }

        var takes = declared.Parameters[0].Type;
        var gives = declared.ReturnType;
        if (!SameNumber(gives, conversion.Type)) yield return new Step(gives, conversion.Type, false);
        yield return new Step(takes, gives, true);
        if (!SameNumber(conversion.Operand.Type, takes)) yield return new Step(conversion.Operand.Type, takes, false);
    }

    private static IEnumerable<Step> ThroughAnEnumsNumber(ITypeSymbol? from, ITypeSymbol? to)
    {
        if (ComparedTypes.IsDecimal(from) && EnumsNumber(to) is { } toNumber)
        {
            yield return new Step(toNumber, to, false);
            yield return new Step(from, toNumber, false);
            yield break;
        }

        if (ComparedTypes.IsDecimal(to) && EnumsNumber(from) is { } fromNumber)
        {
            yield return new Step(fromNumber, to, false);
            yield return new Step(from, fromNumber, false);
            yield break;
        }

        yield return new Step(from, to, false);
    }

    private static ITypeSymbol? EnumsNumber(ITypeSymbol? type)
        => ComparedTypes.Underlying(type) is INamedTypeSymbol { TypeKind: TypeKind.Enum, EnumUnderlyingType: { } number } ? number : null;

    private static bool SameNumber(ITypeSymbol? one, ITypeSymbol? other)
        => SymbolEqualityComparer.Default.Equals(ComparedTypes.Underlying(one), ComparedTypes.Underlying(other));

    private static IOperation? CharReadAsItsNumber(IOperation node)
    {
        while (node is IConversionOperation conversion && !IsFolded(conversion))
        {
            if (ComparedTypes.IsChar(conversion.Operand.Type) && ComparedTypes.IsNumber(conversion.Type)) return conversion.Operand;
            node = conversion.Operand;
        }

        return null;
    }

    private static Refusal? ConvertedUnlikeTheBrowser(Step step)
    {
        if (step.UserDefined) return ComparedTypes.IsDecimal(step.From) || ComparedTypes.IsDecimal(step.To) ? Refusal.CastsADecimal : Refusal.ConvertsByTheAppsConversion;

        var from = step.From;
        var to = step.To;
        var betweenNumbers = (ComparedTypes.IsNumber(from) || ComparedTypes.IsChar(from)) && (ComparedTypes.IsNumber(to) || ComparedTypes.IsChar(to));
        var decimalOnOneSide = ComparedTypes.IsDecimal(from) != ComparedTypes.IsDecimal(to);
        if (!betweenNumbers || !decimalOnOneSide) return null;
        var exact = ComparedTypes.IsDecimal(to) && (ComparedTypes.IsWhole(from) || ComparedTypes.IsChar(from));
        return exact ? null : Refusal.CastsADecimal;
    }

    private static bool TakesTheValue(IConversionOperation conversion)
        => !conversion.Conversion.IsUserDefined && ComparedTypes.IsNullable(conversion.Operand.Type) && conversion.Type is { IsValueType: true } to && !ComparedTypes.IsNullable(to);

    private static bool IsFolded(IConversionOperation conversion)
        => conversion.ConstantValue.HasValue || (conversion.Operand.ConstantValue.HasValue && !conversion.Conversion.IsUserDefined && ComparedTypes.IsNullable(conversion.Type));

    private static bool PassesNoCharacters(IOperation passed)
        => passed is IArrayCreationOperation { Initializer: null, IsImplicit: true } or IArrayCreationOperation { Initializer.ElementValues.Length: 0 };

    private static bool Compares(BinaryOperatorKind kind)
        => kind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals || Orders(kind);

    private static bool Orders(BinaryOperatorKind kind)
        => kind is BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual;

    private static bool Orderable(ITypeSymbol? left, ITypeSymbol? right)
        => (ComparedTypes.IsNumber(left) && ComparedTypes.IsNumber(right)) || (ComparedTypes.IsChar(left) && ComparedTypes.IsChar(right)) || ComparedTypes.KeyedAlike(left, right);

    private static IReadOnlyList<IOperation> OperandsOf(IOperation read) => read switch
    {
        IInvocationOperation call => (call.Instance is { } instance ? [instance] : Enumerable.Empty<IOperation>())
            .Concat(call.Arguments.OrderBy(argument => argument.Parameter?.Ordinal ?? int.MaxValue).Select(argument => argument.Value))
            .ToList(),
        IPropertyReferenceOperation { Instance: { } instance } => [instance],
        _ => [],
    };

    private static IOperation Held(IOperation value)
    {
        var held = value;
        while (held is IConversionOperation converted) held = converted.Operand;
        return held;
    }

    private bool ReadsAnItem(IOperation node)
        => node.DescendantsAndSelf().OfType<IParameterReferenceOperation>().Any(reference => _items.Contains(reference.Parameter));

    private void Refuse(Refusal refusal, IOperation at) => _refused.Add(new Refused(refusal, at));
}
