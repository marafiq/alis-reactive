using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json;

namespace Alis.Reactive.Fusion.FusionTemplates;

internal static class TemplateConditions
{
    private static readonly IReadOnlyDictionary<ExpressionType, string> Compared = new Dictionary<ExpressionType, string>
    {
        [ExpressionType.Equal] = "===",
        [ExpressionType.NotEqual] = "!==",
        [ExpressionType.LessThan] = "<",
        [ExpressionType.LessThanOrEqual] = "<=",
        [ExpressionType.GreaterThan] = ">",
        [ExpressionType.GreaterThanOrEqual] = ">=",
    };

    private static readonly HashSet<ExpressionType> Ordered =
    [
        ExpressionType.LessThan,
        ExpressionType.LessThanOrEqual,
        ExpressionType.GreaterThan,
        ExpressionType.GreaterThanOrEqual,
    ];

    private const string HoldsAValue = "!=window.undefined";

    private static readonly IReadOnlyDictionary<ExpressionType, ExpressionType> Mirrored = new Dictionary<ExpressionType, ExpressionType>
    {
        [ExpressionType.Equal] = ExpressionType.Equal,
        [ExpressionType.NotEqual] = ExpressionType.NotEqual,
        [ExpressionType.LessThan] = ExpressionType.GreaterThan,
        [ExpressionType.LessThanOrEqual] = ExpressionType.GreaterThanOrEqual,
        [ExpressionType.GreaterThan] = ExpressionType.LessThan,
        [ExpressionType.GreaterThanOrEqual] = ExpressionType.LessThanOrEqual,
    };

    internal static string Written<TModel>(Expression<Func<TModel, bool>> condition, TemplateContext context)
        => new Writer<TModel>(condition.Parameters[0], context).Term(condition.Body);

    private sealed class Writer<TModel>(ParameterExpression item, TemplateContext context)
    {
        internal string Term(Expression node) => node switch
        {
            BinaryExpression { NodeType: ExpressionType.AndAlso } both => Side(both.Left, ExpressionType.OrElse) + "&&" + Side(both.Right, ExpressionType.OrElse),
            BinaryExpression { NodeType: ExpressionType.OrElse } either => Term(either.Left) + "||" + Term(either.Right),
            UnaryExpression { NodeType: ExpressionType.Not } not => "!(" + Term(not.Operand) + ")",
            BinaryExpression compared when Compared.ContainsKey(compared.NodeType) => Comparison(compared),
            ConstantExpression { Value: bool constant } => constant ? "true" : "false",
            _ => Alone(Operand(node, node)),
        };

        private string Side(Expression side, ExpressionType grouped) => side.NodeType == grouped ? "(" + Term(side) + ")" : Term(side);

        private static string Alone(Operand operand) => Guarded([operand], operand.Written);

        private string Comparison(BinaryExpression compared)
        {
            var left = Operand(compared.Left, compared);
            var right = Operand(compared.Right, compared);
            var orders = Ordered.Contains(compared.NodeType);
            if (orders && !left.IsConstant && !right.IsConstant) context.RequireMembersTheBrowserOrders(Expression.Lambda<Func<TModel, bool>>(compared, item));
            var constantFirst = left.IsConstant && !right.IsConstant;
            var (first, second, kind) = constantFirst ? (right, left, Mirrored[compared.NodeType]) : (left, right, compared.NodeType);
            first.RefuseAsAConstant(second);
            second.RefuseAsAConstant(first);
            var ordering = first.Written + Compared[kind] + second.Written;
            return Guarded([first, second], orders && compared.IsLifted ? HeldValues(first, second) + ordering : ordering);
        }

        private static string HeldValues(Operand first, Operand second)
            => string.Concat(first.Reads.Concat(second.Reads).Distinct().Select(read => read + HoldsAValue + "&&"));

        private static string Guarded(IReadOnlyList<Operand> operands, string term)
        {
            var holders = operands.SelectMany(operand => operand.Holders).Distinct().ToList();
            return holders.Count == 0 ? term : string.Join("&&", holders) + "&&" + term;
        }

        private Operand Operand(Expression node, Expression term)
        {
            var read = Unconverted(node);
            if (!new ItemFinder(item).Finds(read)) return new Constant(JsonSerializer.Deserialize<JsonElement>(context.ViewValue(Expression.Lambda<Func<TModel, bool>>(term, item))));
            if (read is BinaryExpression arithmetic && Arithmetic.TryGetValue(arithmetic.NodeType, out var operation)) return Product(arithmetic, operation);
            if (IsItemsRead(read)) return Read((MemberExpression)read);
            throw new InvalidOperationException($"A template condition holds '{read}', which Syncfusion's template engine cannot read; compare members of the item with literals, joined by &&, || and !.");
        }

        private static readonly IReadOnlyDictionary<ExpressionType, string> Arithmetic = new Dictionary<ExpressionType, string>
        {
            [ExpressionType.Add] = "adds",
            [ExpressionType.AddChecked] = "adds",
            [ExpressionType.Subtract] = "subtracts",
            [ExpressionType.SubtractChecked] = "subtracts",
            [ExpressionType.Multiply] = "*",
            [ExpressionType.MultiplyChecked] = "*",
            [ExpressionType.Divide] = "/",
        };

        private Operand Product(BinaryExpression arithmetic, string operation)
        {
            var left = Unconverted(arithmetic.Left);
            var right = Unconverted(arithmetic.Right);
            var named = $"{CSharpText(left)} and {CSharpText(right)}";
            if (operation == "adds") throw new InvalidOperationException($"A template condition adds {named}, which Syncfusion's template engine reads as one word; compare with a member the server computes on the item.");
            if (operation == "subtracts") throw new InvalidOperationException($"A template condition subtracts {CSharpText(right)} from {CSharpText(left)}, which Syncfusion's template engine reads as one word; compare with a member the server computes on the item.");
            if (!IsItemsRead(left) || !IsItemsRead(right)) throw new InvalidOperationException($"A template condition computes {named} with '{operation}', which Syncfusion's template engine reads as a number and a member; compare with a member the server computes on the item.");
            var first = Read((MemberExpression)left);
            var second = Read((MemberExpression)right);
            return new Computed(first.Written + operation + second.Written, [.. first.Holders, .. second.Holders], [.. first.Reads, .. second.Reads]);
        }

        private Read Read(MemberExpression member)
        {
            var path = context.Path(Expression.Lambda<Func<TModel, object>>(Expression.Convert(member, typeof(object)), item));
            var named = CSharpText(member);
            var holders = Enumerable.Range(1, path.Count - 1).Select(count => TemplateReads.Path(path.Take(count), named)).ToList();
            return new Read(TemplateReads.Path(path, named), holders, named);
        }

        private bool IsItemsRead(Expression node)
        {
            var reached = node;
            while (reached is MemberExpression { Expression: { } holder }) reached = holder;
            return node is MemberExpression && reached == item;
        }

        private string CSharpText(Expression node) => node is MemberExpression member && member.Expression is { } holder && holder != item
            ? CSharpText(holder) + "." + member.Member.Name
            : node is MemberExpression own ? own.Member.Name : node.ToString();

        private static Expression Unconverted(Expression node) => node is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } converted ? Unconverted(converted.Operand) : node;
    }

    private abstract class Operand
    {
        internal abstract string Written { get; }

        internal abstract IReadOnlyList<string> Holders { get; }

        internal abstract IReadOnlyList<string> Reads { get; }

        internal virtual bool IsConstant => false;

        internal virtual string Named => Written;

        internal virtual void RefuseAsAConstant(Operand compared)
        {
        }
    }

    private sealed class Read(string written, IReadOnlyList<string> holders, string named) : Operand
    {
        internal override string Written => written;

        internal override IReadOnlyList<string> Holders => holders;

        internal override IReadOnlyList<string> Reads => [written];

        internal override string Named => named;
    }

    private sealed class Computed(string written, IReadOnlyList<string> holders, IReadOnlyList<string> reads) : Operand
    {
        internal override string Written => written;

        internal override IReadOnlyList<string> Holders => holders;

        internal override IReadOnlyList<string> Reads => reads;
    }

    private sealed class Constant(JsonElement value) : Operand
    {
        internal override string Written => WrittenAs() ?? throw new InvalidOperationException("A constant is written only once it is read back.");

        internal override IReadOnlyList<string> Holders => [];

        internal override IReadOnlyList<string> Reads => [];

        internal override bool IsConstant => true;

        internal override void RefuseAsAConstant(Operand compared)
        {
            if (WrittenAs() is null) throw new InvalidOperationException($"A template condition compares {compared.Named} with {Shown()}, which Syncfusion's template engine cannot read back as written; compare with true, false, a whole number or plain text, or with a boolean member the server sets on the item.");
        }

        private string? WrittenAs() => value.ValueKind switch
        {
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            JsonValueKind.String when TemplateReads.IsPlain(value.GetString()!) => "'" + value.GetString() + "'",
            JsonValueKind.Number when value.TryGetDecimal(out var number) => Whole(number),
            _ => null,
        };

        private static string? Whole(decimal number) => number >= 0 && number == decimal.Truncate(number) ? number.ToString("0", CultureInfo.InvariantCulture) : null;

        private string Shown() => value.ValueKind == JsonValueKind.String ? "\"" + value.GetString() + "\"" : value.GetRawText();
    }

    private sealed class ItemFinder(ParameterExpression item) : ExpressionVisitor
    {
        private bool _found;

        internal bool Finds(Expression node)
        {
            Visit(node);
            return _found;
        }

        protected override Expression VisitParameter(ParameterExpression node)
        {
            _found |= node == item;
            return node;
        }
    }
}
