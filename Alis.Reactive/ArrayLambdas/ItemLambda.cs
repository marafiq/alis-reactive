using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq.Expressions;
using System.Text.Json;
using Alis.Reactive.Conditions;
using Alis.Reactive.PathsAndWire;
using Alis.Reactive.Schema;
using Alis.Reactive.TypeKnowledge;
using Alis.Reactive.ValuesAndSources;
using LinqExpression = System.Linq.Expressions.Expression;
using PlanExpression = Alis.Reactive.Schema.Expression;

namespace Alis.Reactive.ArrayLambdas;

internal sealed class ItemLambda
{
    private const string Item = "item";
    private const string Left = "left";
    private const string Right = "right";
    private const string ComparesAFractionWrittenAsText = "compares a float or double the JSON writes as text, whose text does not equal as the number does, as -0 and 0 or NaN and NaN; compare it on the server.";

    private static readonly Dictionary<ExpressionType, (Operator Op, bool Orders)> Comparisons = new()
    {
        [ExpressionType.Equal] = (Operator.Eq, false),
        [ExpressionType.NotEqual] = (Operator.Neq, false),
        [ExpressionType.LessThan] = (Operator.Lt, true),
        [ExpressionType.LessThanOrEqual] = (Operator.Lte, true),
        [ExpressionType.GreaterThan] = (Operator.Gt, true),
        [ExpressionType.GreaterThanOrEqual] = (Operator.Gte, true),
    };

    private readonly LambdaExpression _lambda;
    private readonly Dictionary<ParameterExpression, string> _items;
    private readonly HashSet<ParameterExpression> _heldInTheBase;
    private readonly HeldForm _form;
    private readonly RuleCheck? _check;
    private readonly HeldForm _datesJudgedBy;

    private ItemLambda(LambdaExpression lambda, Dictionary<ParameterExpression, string> items, HashSet<ParameterExpression> heldInTheBase, HeldForm form,
        RuleCheck? check, HeldForm datesJudgedBy)
    {
        _lambda = lambda;
        _items = items;
        _heldInTheBase = heldInTheBase;
        _form = form;
        _check = check;
        _datesJudgedBy = datesJudgedBy;
    }

    internal static FnExpression Of(LambdaExpression lambda, HeldForm form) => Outermost(lambda, form).Fn(lambda, body => body);

    internal static FnExpression Checking(LambdaExpression test, HeldForm valueForm, string term, HeldForm datesJudgedBy)
        => new ItemLambda(test, [], [], valueForm, new RuleCheck(term, test.Parameters[0]), datesJudgedBy).Fn(test, body => body);

    internal static FnExpression CheckingAMemberBesideItsPeer(LinqExpression test, ParameterExpression member, LambdaExpression peer, HeldForm form, string term, HeldForm datesJudgedBy)
    {
        var checkedModel = Item + "1";
        var items = new Dictionary<ParameterExpression, string> { [member] = checkedModel, [peer.Parameters[0]] = checkedModel };
        var read = new ItemLambda(peer, items, [], form, new RuleCheck(term, null), datesJudgedBy);
        return new FnExpression([checkedModel], read.Term(test));
    }

    internal static FnExpression CheckingAnItemBesideItsHolder(LinqExpression test, ParameterExpression item, string itemName, LambdaExpression peer, HeldForm itemsForm, string term, HeldForm datesJudgedBy)
    {
        var holder = peer.Parameters[0];
        var holderName = Item + "1";
        var read = new ItemLambda(peer, new Dictionary<ParameterExpression, string> { [item] = itemName, [holder] = holderName }, [holder], itemsForm, new RuleCheck(term, item), datesJudgedBy);
        return new FnExpression([itemName, holderName], read.Term(test));
    }

    internal static InvalidOperationException WrittenUnlikeItsBase(string named, WrittenMember written, HeldForm form)
        => new($"'{named}' is written by {written.WhatWritesItsOwnForm}, unlike {form.BaseFormName}, so the browser does not hold the value .NET computes with; take it whole in a Select, or compute on the server.");

    internal static (FnExpression Function, HeldForm Form) Selecting(LambdaExpression field, HeldForm form, bool fieldHoldsNull)
        => Outermost(field, form).Fn(field, body => fieldHoldsNull ? body : new OpExpression(Operator.NonNull, [body]), takenAsHeld: _ => true, Termed);

    internal static FnExpression Totalling(LambdaExpression term, HeldForm form)
        => Outermost(term, form).Fn(term, body => body, takenAsHeld: member => !member.HasItsOwnConverter && ComparedTypes.IsDecimal(member.Contract.Type), InItsNumber).Function;

    internal static FnExpression EveryItem() => new([Item + "1"], new LitExpression(JsonSerializer.SerializeToElement(true)));

    internal static FnExpression Comparing(LambdaExpression key, HeldForm form, Operator comparison, bool descending)
        => Outermost(key, form).Sort(key, comparison, descending);

    internal HeldForm Form => _form;

    internal FnExpression Inner(LambdaExpression inner) => Fn(inner, body => body);

    internal FnExpression EveryInnerItem() => new([NextItem], new LitExpression(JsonSerializer.SerializeToElement(true)));

    internal HeldForm FormOf(LinqExpression read) => ReadsItsOwnForm(read, out var own) ? _form.WrittenBy(own.Written, own.Named) : FormOfItsValue(read);

    internal static void RequireMembersTheBrowserOrders(LambdaExpression ordering, HeldForm form)
    {
        var item = new ItemFinder([ordering.Parameters[0]]);
        var ordersTwoMembers = ordering.Body is BinaryExpression compared && Comparisons.TryGetValue(compared.NodeType, out var comparison) && comparison.Orders
            && item.Finds(compared.Left) && item.Finds(compared.Right);
        if (!ordersTwoMembers) throw new InvalidOperationException($"'{Printed.Of(ordering.Body)}' orders no two members of the item; pass an ordering such as m => m.Beds > m.Taken.");
        Of(ordering, form);
    }

    internal static InvalidOperationException NoBrowserForm(LinqExpression term)
        => Refused(term, "has no browser form in a list's lambda; use a member the framework translates, or move the work to the server.");

    private static ItemLambda Outermost(LambdaExpression lambda, HeldForm form) => new(lambda, [], [], form, null, form);

    private ItemLambda Binding(Dictionary<ParameterExpression, string> items) => new(_lambda, items, _heldInTheBase, _form, _check, _datesJudgedBy);

    private string TermOf(BinaryExpression comparison) => _check?.Term ?? Printed.Of(comparison);

    private string Named(LinqExpression read, string asWritten) => _check is { Value: { } value } check && new ItemFinder([value]).Finds(read) ? check.Term : asWritten;

    private HeldForm FormRootedAt(ParameterExpression root) => _heldInTheBase.Contains(root) ? _form.Base : _form;

    private string NextDepth => (new HashSet<string>(_items.Values).Count + 1).ToString(CultureInfo.InvariantCulture);

    private string NextItem => Item + NextDepth;

    private FnExpression Fn(LambdaExpression lambda, Func<PlanExpression, PlanExpression> shaped) => Fn(lambda, shaped, takenAsHeld: _ => false, Termed).Function;

    private (FnExpression Function, HeldForm Form) Fn(LambdaExpression lambda, Func<PlanExpression, PlanExpression> shaped, Func<WrittenMember, bool> takenAsHeld,
        Func<ItemLambda, LinqExpression, PlanExpression> termOf)
    {
        var name = NextItem;
        var items = new Dictionary<ParameterExpression, string>(_items) { [lambda.Parameters[0]] = name };
        var body = Binding(items);
        if (body.ReadsItsOwnForm(lambda.Body, out var read) && takenAsHeld(read.Written))
            return (new FnExpression([name], shaped(read.Value)), _form.WrittenBy(read.Written, read.Named));
        return (new FnExpression([name], shaped(termOf(body, lambda.Body))), body.FormOfItsValue(lambda.Body));
    }

    private static PlanExpression Termed(ItemLambda body, LinqExpression node) => body.Term(node);

    private static PlanExpression InItsNumber(ItemLambda body, LinqExpression node) => body.NumberOf(node);

    private HeldForm FormOfItsValue(LinqExpression node) => Computes(node) ? _form.Computed : _form.Base;

    private bool Computes(LinqExpression node) => node switch
    {
        BinaryExpression { NodeType: ExpressionType.AndAlso or ExpressionType.OrElse } => true,
        BinaryExpression comparison when Comparisons.ContainsKey(comparison.NodeType) => true,
        UnaryExpression { NodeType: ExpressionType.Not } negation when negation.Type == typeof(bool) => true,
        _ => ComputesWhatItReads(Unconverted(node)),
    };

    private bool ComputesWhatItReads(LinqExpression read) => read switch
    {
        _ when !ReadsAnItem(read) => false,
        _ when TranslatedMembers.TakesANullablesValue(read, out var nullable) => Computes(nullable),
        _ when TranslatedMembers.Computes(read) => true,
        UnaryExpression { NodeType: ExpressionType.ArrayLength } => true,
        UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } valueOf => Computes(valueOf.Operand),
        BinaryExpression { NodeType: ExpressionType.Coalesce } coalesce => Computes(coalesce.Left) || Computes(coalesce.Right),
        ConditionalExpression choice => Computes(choice.IfTrue) || Computes(choice.IfFalse),
        _ => false,
    };

    private PlanExpression NumberOf(LinqExpression node)
    {
        var heldAsItsNumber = ComparedTypes.IsNumber(node.Type) && !ComparedTypes.IsDecimal(node.Type) && !Computes(node);
        return heldAsItsNumber ? _form.Base.AsItsNumber(node.Type, Term(node)) : Term(node);
    }

    private bool HoldsADecimalAsText(LinqExpression node) => ComparedTypes.IsDecimal(node.Type) && !Computes(node) && _form.Base.WritesItsNumberAsText(node.Type);

    internal static FnExpression ReadingEveryKey(LambdaExpression key, HeldForm form, Operator comparison) => Outermost(key, form).EveryKeyRead(key, comparison);

    internal static HeldForm FormOfAKey(LambdaExpression key, HeldForm form)
    {
        var keyed = Outermost(key, form);
        var reading = keyed.Binding(new Dictionary<ParameterExpression, string> { [key.Parameters[0]] = keyed.NextItem });
        return reading.Computes(key.Body) ? form.Computed : form;
    }

    private FnExpression EveryKeyRead(LambdaExpression key, Operator comparison)
    {
        var item = NextItem;
        var read = KeyOf(key, item);
        return new FnExpression([item], new OpExpression(Operator.Eq, [new OpExpression(comparison, [read, read]), new LitExpression(JsonSerializer.SerializeToElement(0))]));
    }

    private FnExpression Sort(LambdaExpression key, Operator comparison, bool descending)
    {
        var depth = NextDepth;
        var left = Left + depth;
        var right = Right + depth;
        var leftKey = KeyOf(key, left);
        var rightKey = KeyOf(key, right);
        return new FnExpression([left, right], new OpExpression(comparison, descending ? [rightKey, leftKey] : [leftKey, rightKey]));
    }

    private PlanExpression KeyOf(LambdaExpression key, string item)
    {
        var items = new Dictionary<ParameterExpression, string>(_items) { [key.Parameters[0]] = item };
        return Keys.Of(key.Body.Type, Binding(items).Term(key.Body), _form);
    }

    internal PlanExpression Term(LinqExpression node) => node switch
    {
        BinaryExpression { NodeType: ExpressionType.AndAlso } both => new OpExpression(Operator.And, [Term(both.Left), Term(both.Right)]),
        BinaryExpression { NodeType: ExpressionType.OrElse } either => new OpExpression(Operator.Or, [Term(either.Left), Term(either.Right)]),
        BinaryExpression comparison when Comparisons.TryGetValue(comparison.NodeType, out var compared) => Compared(comparison, compared.Op, compared.Orders),
        UnaryExpression { NodeType: ExpressionType.Not } negation when negation.Type == typeof(bool) => new OpExpression(Operator.Not, [Term(negation.Operand)]),
        _ => Read(node),
    };

    private PlanExpression Read(LinqExpression node)
    {
        RefuseACharReadAsItsNumber(node);
        var read = Unconverted(node);
        if (!ReadsAnItem(read)) return _form.Base.Beside(ViewValues.Of(read), read.Type);
        if (TranslatedMembers.TryTranslating(read, this, out var translated)) return translated;
        if (ReadsItsOwnForm(read, out var own)) throw WrittenUnlikeItsBase(Named(read, own.Named), own.Written, _form);
        return read switch
        {
            ParameterExpression item when _items.TryGetValue(item, out var name) => new RefExpression(name),
            UnaryExpression { NodeType: ExpressionType.ArrayLength } length => ListForms.Length(Read(length.Operand)),
            UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } valueOf => new OpExpression(Operator.NullableValue, [Read(valueOf.Operand)]),
            BinaryExpression { NodeType: ExpressionType.Coalesce } coalesce => Coalesced(coalesce),
            ConditionalExpression choice => new OpExpression(Operator.Cond, [Term(choice.Test), .. InOneForm(choice.IfTrue, choice.IfFalse)]),
            MemberExpression member => DataRead(member),
            _ => throw NoBrowserForm(read),
        };
    }

    private DataExpression DataRead(MemberExpression member)
    {
        RefuseAReadPastAnItemItsConverterWrites(member);
        if (!ReadsAPath(member, out var root)) throw NoBrowserForm(member);
        var path = PathOf(member, root);
        return Data(path, root);
    }

    private void RefuseAReadPastAnItemItsConverterWrites(MemberExpression member)
    {
        LinqExpression node = member;
        while (node is MemberExpression { Expression: { } holder }) node = holder;
        if (node is not ParameterExpression item || !_items.ContainsKey(item)) return;
        if (FormRootedAt(item).Own is not { Member.HasItsOwnConverter: true }) return;
        throw new InvalidOperationException(
            $"'{Printed.Of(member)}' reads past '{Printed.Of(item)}', which its own JSON converter writes, so the browser holds what the converter writes, not its members; read '{Printed.Of(item)}' itself, or read past it on the server.");
    }

    private DataExpression Data(MemberPath path, ParameterExpression root) => new(path.DataSteps(), new RefExpression(_items[root]));

    private bool ReadsAPath(MemberExpression member, [NotNullWhen(true)] out ParameterExpression? root)
    {
        var holders = new List<LinqExpression>();
        LinqExpression node = member;
        while (node is MemberExpression { Expression: { } holder })
        {
            holders.Add(holder);
            node = holder;
        }

        root = node is ParameterExpression item && _items.ContainsKey(item) ? item : null;
        if (root is null) return false;
        var form = FormRootedAt(root);
        if (!holders.Exists(holder => form.WritesAsAScalar(holder.Type))) return true;
        root = null;
        return false;
    }

    private MemberPath PathOf(MemberExpression member, ParameterExpression root)
    {
        if (!MemberPath.TryOf(member, root, _lambda, FormRootedAt(root).DataOptions, out var path)) throw NoBrowserForm(member);
        path.RefuseAReadPastItsOwnConverter(Printed.Of(member));
        return path;
    }

    private bool ReadsItsOwnForm(LinqExpression node, [NotNullWhen(true)] out OwnFormRead? read)
    {
        if (node is ParameterExpression item && _items.TryGetValue(item, out var name) && FormRootedAt(item).Own is { } own)
        {
            read = new OwnFormRead(item, own.Read, own.Member, new RefExpression(name));
            return true;
        }

        read = null;
        if (node is not MemberExpression member || TranslatedMembers.Translates(member) || !ReadsAPath(member, out var root)) return false;
        var path = PathOf(member, root);
        read = path.Member.HoldsItsOwnForm ? new OwnFormRead(member, Printed.Of(member), path.Member, Data(path, root)) : null;
        return read is not null;
    }

    private OpExpression Coalesced(BinaryExpression coalesce)
    {
        if (coalesce.Conversion is not null)
            throw Refused(coalesce, "converts its left side by a user-defined conversion, which the browser does not have; coalesce values of one type, or move the work to the server.");
        if (ComparedTypes.WidensAFloat(coalesce.Left.Type, coalesce.Type)) throw AFloatWidened(coalesce.Left);
        return new OpExpression(Operator.Coalesce, InOneForm(coalesce.Left, coalesce.Right));
    }

    private PlanExpression[] InOneForm(LinqExpression one, LinqExpression other)
        => Computes(one) == Computes(other) ? [Term(one), Term(other)] : [InTheLiveForm(one), InTheLiveForm(other)];

    private PlanExpression InTheLiveForm(LinqExpression node) => Computes(node) ? Term(node) : _form.Base.IntoLive(node.Type, Term(node), Choices.JoinsAValueWrittenOtherwise);

    private PlanExpression BesideItsPartner(LinqExpression node, LinqExpression partner) => Computes(partner) && !Computes(node) ? InTheLiveForm(node) : NumberOf(node);

    private OpExpression Compared(BinaryExpression comparison, Operator op, bool orders)
    {
        var left = Unconverted(comparison.Left);
        var right = Unconverted(comparison.Right);
        var leftReadsAnItem = ReadsAnItem(left);
        var rightReadsAnItem = ReadsAnItem(right);
        if (!leftReadsAnItem && !rightReadsAnItem) throw ViewValues.Computed(comparison);
        if (leftReadsAnItem && rightReadsAnItem)
        {
            if (ComparedTypes.IsChar(left.Type) != ComparedTypes.IsChar(right.Type)) throw ACharReadAsItsNumber(ComparedTypes.IsChar(left.Type) ? left : right);
            RefuseAMemberInItsOwnFormBesideAnother(comparison, left, right);
            RefuseADateTheAppsConverterWrites(comparison, left.Type);
            RefuseADateTheAppsConverterWrites(comparison, right.Type);
            RequireComparableMembers(comparison, left.Type, right.Type, orders);
            var aMemberHoldsADecimalAsText = HoldsADecimalAsText(left) || HoldsADecimalAsText(right);
            if (orders && aMemberHoldsADecimalAsText) throw ViewValues.OrdersAValueWrittenAsText(TermOf(comparison), typeof(decimal));
            if (aMemberHoldsADecimalAsText) return EqualByValue(op, [Keys.Of(left.Type, Read(left), _form), Keys.Of(right.Type, Read(right), _form)]);
            return new OpExpression(op, [Keys.Of(left.Type, BesideItsPartner(left, right), _form), Keys.Of(right.Type, BesideItsPartner(right, left), _form)]);
        }

        var member = leftReadsAnItem ? left : right;
        var held = leftReadsAnItem ? right : left;
        var aCharBesideANumberOtherThanAnInt = ComparedTypes.IsChar(member.Type) && ComparedTypes.IsNumber(held.Type) && (Nullable.GetUnderlyingType(held.Type) ?? held.Type) != typeof(int);
        if (aCharBesideANumberOtherThanAnInt) throw ACharReadAsItsNumber(member);
        if (ReadsItsOwnForm(member, out var inItsOwnForm)) return ComparedInItsOwnForm(comparison, op, orders, inItsOwnForm, held, leftReadsAnItem);
        RefuseADateTheAppsConverterWrites(comparison, member.Type);
        var writtenAs = ViewValues.WrittenAs(member, held);
        var membersForm = FormOfItsValue(member);
        var written = TranslatedMembers.ReadsADayOfTheWeek(member) ? DayNumber(ViewValues.Of(held)) : membersForm.Beside(ViewValues.Held(ViewValues.Of(held), held.Type, writtenAs, membersForm.DataOptions), writtenAs);
        RequireComparableValue(comparison, written.Value, member.Type, orders);
        RequireAValueThatEqualsAsItsNumber(comparison, written.Value, member.Type);
        var memberRead = Keys.Of(member.Type, Read(member), _form);
        var value = Keys.Of(member.Type, written, _form);
        PlanExpression[] operands = leftReadsAnItem ? [memberRead, value] : [value, memberRead];
        var aDecimalWrittenAsText = written.Value.ValueKind == JsonValueKind.String && ComparedTypes.IsDecimal(member.Type);
        return aDecimalWrittenAsText ? EqualByValue(op, operands) : new OpExpression(op, operands);
    }

    private OpExpression ComparedInItsOwnForm(BinaryExpression comparison, Operator op, bool orders, OwnFormRead read, LinqExpression held, bool memberOnTheLeft)
    {
        var member = read.Member;
        var written = read.Written;
        var unlikeTheBase = $"'{read.Named}', which {written.WhatWritesItsOwnForm} writes unlike {_form.BaseFormName}";
        if (orders) throw ComparisonRefused(comparison, $"orders {unlikeTheBase}, so the browser does not order it as .NET does; order it on the server.");
        if (!_form.Computed.WritesAsAScalar(member.Type)) throw ComparisonRefused(comparison, $"compares {unlikeTheBase}, and .NET compares the object it holds; compare it on the server.");
        if (Keys.IsDateOrTime(member.Type)) throw ComparisonRefused(comparison, "compares a date or a time its own converter writes, whose text the converter decides; compare it on the server.");
        var writtenAs = ViewValues.WrittenAs(member, held);
        var value = written.Written(ViewValues.Held(ViewValues.Of(held), held.Type, writtenAs, _form.Base.DataOptions), writtenAs);
        var writtenAsText = value.ValueKind == JsonValueKind.String;
        if (writtenAsText && ComparedTypes.IsBinaryFraction(member.Type)) throw ComparisonRefused(comparison, ComparesAFractionWrittenAsText);
        if (writtenAsText && ComparedTypes.IsDecimal(member.Type) && written.HasItsOwnConverter)
            throw ComparisonRefused(comparison, "compares a decimal its own converter writes as text, whose text the converter decides; compare it on the server.");
        var data = read.Value;
        var literal = new LitExpression(value);
        PlanExpression[] operands = memberOnTheLeft ? [data, literal] : [literal, data];
        var comparedAsDecimals = ComparedTypes.IsDecimal(member.Type) && !written.HasItsOwnConverter;
        return comparedAsDecimals ? EqualByValue(op, operands) : new OpExpression(op, operands);
    }

    private static OpExpression EqualByValue(Operator op, PlanExpression[] operands)
    {
        var equal = new OpExpression(Operator.EqDecimal, operands);
        return op == Operator.Eq ? equal : new OpExpression(Operator.Not, [equal]);
    }

    private void RefuseADateTheAppsConverterWrites(BinaryExpression comparison, Type compared)
    {
        if (Keys.WrittenByAConverterOfTheApps(compared, _datesJudgedBy)) throw Keys.ComparesADateTheAppsConverterWrites(TermOf(comparison), compared);
    }

    private void RefuseAMemberInItsOwnFormBesideAnother(BinaryExpression comparison, LinqExpression left, LinqExpression right)
    {
        if (!ReadsItsOwnForm(left, out var read) && !ReadsItsOwnForm(right, out read)) return;
        throw ComparisonRefused(comparison, $"compares two members, and {read.Written.WhatWritesItsOwnForm} writes '{read.Named}' unlike {_form.BaseFormName}, so the browser does not compare them as .NET does; compare them on the server.");
    }

    private void RequireComparableMembers(BinaryExpression comparison, Type left, Type right, bool orders)
    {
        if (orders)
        {
            var orderable = (ComparedTypes.IsNumber(left) && ComparedTypes.IsNumber(right)) || (ComparedTypes.IsChar(left) && ComparedTypes.IsChar(right)) || Keys.KeyedAlike(left, right);
            if (!orderable) throw ComparisonRefused(comparison, "orders values the browser cannot order as .NET does; order numbers, a char, or a date or a time, or order on the server.");
            return;
        }

        if (!_form.WritesAsAScalar(left) || !_form.WritesAsAScalar(right)) throw ComparesObjects(comparison);
    }

    private void RequireComparableValue(BinaryExpression comparison, JsonElement written, Type member, bool orders)
    {
        if (written.ValueKind is JsonValueKind.Object or JsonValueKind.Array) throw ComparesObjects(comparison);
        ViewValues.RefuseAnOrderingOfText(TermOf(comparison), written, member, orders);
    }

    private void RequireAValueThatEqualsAsItsNumber(BinaryExpression comparison, JsonElement written, Type member)
    {
        var aFractionWrittenAsText = written.ValueKind == JsonValueKind.String && ComparedTypes.IsBinaryFraction(member);
        if (aFractionWrittenAsText) throw ComparisonRefused(comparison, ComparesAFractionWrittenAsText);
    }

    private static LitExpression DayNumber(object? day) => new(JsonSerializer.SerializeToElement(day is null ? (int?)null : Convert.ToInt32(day, CultureInfo.InvariantCulture)));

    private LinqExpression Unconverted(LinqExpression node)
    {
        while (node is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } conversion)
        {
            if (ComparedTypes.Narrows(conversion.Operand.Type, conversion.Type))
                throw Refused(conversion, "casts a number to a narrower one, which changes the value as C# computes it and not as the browser does; compare the member itself.");
            if (conversion.Method is not null && !TranslatedMembers.IsAnExactDecimalConversion(conversion)) throw ConvertedUnlikeTheBrowser(conversion);
            if (ComparedTypes.WidensAFloat(conversion.Operand.Type, conversion.Type)) throw AFloatWidened(conversion.Operand);
            var takesTheValue = conversion is { IsLifted: true, IsLiftedToNull: false, Method: null };
            if (takesTheValue && ReadsAnItem(conversion.Operand)) return conversion;
            if (takesTheValue && ViewValues.Of(conversion.Operand) is null)
            {
                throw new InvalidOperationException(
                    $"'{Printed.Of(conversion.Operand)}' is null when the view renders, and the cast takes its value, which .NET refuses; compare the nullable itself, such as d => d.Priority == limit.");
            }

            node = conversion.Operand;
        }

        return node;
    }

    private static void RefuseACharReadAsItsNumber(LinqExpression node)
    {
        while (node is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } conversion)
        {
            if (ComparedTypes.IsChar(conversion.Operand.Type) && ComparedTypes.IsNumber(conversion.Type)) throw ACharReadAsItsNumber(conversion.Operand);
            node = conversion.Operand;
        }
    }

    private static InvalidOperationException AFloatWidened(LinqExpression read)
        => Refused(read, "is a float widened to a double, which .NET reads as the float's binary value, 0.10000000149011612 for 0.1f, and the browser as its text, 0.1; compare it with a float value, such as d => d.Weight == 0.1f, or declare it double or decimal.");

    private static InvalidOperationException ACharReadAsItsNumber(LinqExpression read)
        => Refused(read, "is a char read as its number, and the browser holds a char as its text, with no number; compare the char itself, such as d => d.Route == 'I', or move the work to the server.");

    internal bool ReadsAnItem(LinqExpression node) => new ItemFinder(_items.Keys).Finds(node);

    private static InvalidOperationException ConvertedUnlikeTheBrowser(UnaryExpression conversion)
    {
        var operand = Printed.Of(conversion.Operand);
        var castsADecimal = ComparedTypes.IsDecimal(conversion.Type) || ComparedTypes.IsDecimal(conversion.Operand.Type);
        if (castsADecimal) return new($"'{operand}' is cast to or from decimal, which rounds as C# computes it and not as the browser does; keep the member's own type, or move the work to the server.");
        return new($"'{operand}' is converted by a user-defined conversion, which the browser does not have; compare a member it reads, such as d => d.Seal.Tag == \"S4\", or move the work to the server.");
    }

    private InvalidOperationException ComparesObjects(BinaryExpression comparison)
        => ComparisonRefused(comparison, "compares objects, and the browser compares objects by reference; compare a member of each, such as d => d.Carer.Name == lead.");

    private InvalidOperationException ComparisonRefused(BinaryExpression comparison, string reason) => new($"'{TermOf(comparison)}' {reason}");

    private static InvalidOperationException Refused(LinqExpression term, string reason) => new($"'{Printed.Of(term)}' {reason}");

    private sealed record OwnFormRead(LinqExpression Member, string Named, WrittenMember Written, PlanExpression Value);

    private sealed record RuleCheck(string Term, ParameterExpression? Value);

    internal sealed class ItemFinder(ICollection<ParameterExpression> items) : ExpressionVisitor
    {
        private bool _found;

        internal bool Finds(LinqExpression node)
        {
            _found = false;
            Visit(node);
            return _found;
        }

        protected override LinqExpression VisitParameter(ParameterExpression node)
        {
            _found |= items.Contains(node);
            return node;
        }
    }
}
