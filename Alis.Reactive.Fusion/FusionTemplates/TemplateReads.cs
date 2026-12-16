using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Alis.Reactive.Fusion.FusionTemplates;

internal static class TemplateReads
{
    private const string Readable = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 _-.";

    private const string Opening = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ_";

    private const string Following = Opening + "0123456789";

    private const string Rewritten = "'\"\\,{}$@#\n\r";

    internal static bool IsPlain(string text) => text.All(letter => Readable.IndexOf(letter) >= 0) && !text.Contains("  ");

    internal static string Text(IReadOnlyList<string> path, string member) => Guarded(path, member, "${alisFusionText(" + Item(path, member) + ")}");

    internal static string Url(IReadOnlyList<string> path, string member) => Guarded(path, member, "${alisFusionUrl(" + Item(path, member) + ")}");

    internal static string Guarded(IReadOnlyList<string> path, string member, string content)
        => path.Count == 1 ? content : "${if(" + Holders(path, member) + ")}" + content + "${/if}";

    internal static string Holders(IReadOnlyList<string> path, string member)
        => string.Join("&&", Enumerable.Range(1, path.Count - 1).Select(count => Path(path.Take(count), member)));

    internal static string Path(IEnumerable<string> names, string member)
    {
        var steps = names.ToList();
        return First(steps[0], member) + string.Concat(steps.Skip(1).Select(step => Step(step, member)));
    }

    internal static string Named(Expression read) => read switch
    {
        UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } converted => Named(converted.Operand),
        MemberExpression { Expression: MemberExpression holder } member => Named(holder) + "." + member.Member.Name,
        MemberExpression member => member.Member.Name,
        _ => read.ToString(),
    };

    private static string Item(IEnumerable<string> names, string member) => "data" + string.Concat(names.Select(step => Step(step, member)));

    private static string First(string name, string member)
        => IsIdentifier(Written(name, member))
            ? name
            : throw new InvalidOperationException($"A template reads {member} in a condition Syncfusion's template engine runs on each item, and the app's JSON names its first member \"{name}\", which is no JavaScript identifier, so the engine reads it as code; give that member a JSON name of ASCII letters, digits and _ by its JsonPropertyName.");

    private static string Step(string name, string member) => IsIdentifier(Written(name, member)) ? "." + name : "['" + name + "']";

    private static string Written(string name, string member)
        => name.Any(letter => Rewritten.IndexOf(letter) >= 0) || name.Zip(name.Skip(1), (one, next) => IsSpace(one) && IsSpace(next)).Any(run => run)
            ? throw new InvalidOperationException($"A template reads {member}, and the app's JSON names one of its members \"{name}\", which holds a quote, a backslash, a comma, a brace, $, @, #, a line break or a run of spaces that Syncfusion's template engine rewrites as it compiles the template; give that member a JSON name of ASCII letters, digits, _ and - by its JsonPropertyName.")
            : name;

    private static bool IsSpace(char letter) => char.IsWhiteSpace(letter) || letter == '\uFEFF';

    private static bool IsIdentifier(string name)
        => name.Length > 0 && Opening.IndexOf(name[0]) >= 0 && name.All(letter => Following.IndexOf(letter) >= 0);
}
