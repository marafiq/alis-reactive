using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Alis.Reactive.Schema;

internal sealed class Registration
{
    internal Registration(
        string validator,
        string ruleSet,
        JsonElement start,
        IReadOnlyList<BoundObject> objects,
        IReadOnlyList<BoundList> lists,
        BoundWhiteSpace whiteSpace,
        RuleGroup rules)
    {
        Validator = validator;
        RuleSet = ruleSet;
        Start = start;
        Objects = objects;
        Lists = lists;
        WhiteSpace = whiteSpace;
        Rules = rules;
    }

    public string Validator { get; }

    public string RuleSet { get; }

    public JsonElement Start { get; }

    public IReadOnlyList<BoundObject> Objects { get; }

    public IReadOnlyList<BoundList> Lists { get; }

    public BoundWhiteSpace WhiteSpace { get; }

    public RuleGroup Rules { get; }
}

internal sealed class BoundObject
{
    internal BoundObject(IReadOnlyList<RegistrationStep> path, JsonElement start, BoundObjectJson json)
    {
        Path = path;
        Start = start;
        Json = json;
    }

    public IReadOnlyList<RegistrationStep> Path { get; }

    public JsonElement Start { get; }

    public BoundObjectJson Json { get; }
}

[JsonConverter(typeof(ChoiceConverter<BoundObjectJson>))]
internal sealed class BoundObjectJson : IChoice
{
    internal static readonly BoundObjectJson Fill = new("fill");
    internal static readonly BoundObjectJson Replace = new("replace");

    private BoundObjectJson(string text)
    {
        Text = text;
    }

    public string Text { get; }
}

internal sealed class BoundList
{
    internal BoundList(IReadOnlyList<RegistrationStep> path, JsonElement item, BoundListJson json, BoundListEmptyField emptyField)
    {
        Path = path;
        Item = item;
        Json = json;
        EmptyField = emptyField;
    }

    public IReadOnlyList<RegistrationStep> Path { get; }

    public JsonElement Item { get; }

    public BoundListJson Json { get; }

    public BoundListEmptyField EmptyField { get; }
}

[JsonConverter(typeof(ChoiceConverter<BoundListJson>))]
internal sealed class BoundListJson : IChoice
{
    internal static readonly BoundListJson Append = new("append");
    internal static readonly BoundListJson Replace = new("replace");

    private BoundListJson(string text)
    {
        Text = text;
    }

    public string Text { get; }
}

[JsonConverter(typeof(ChoiceConverter<BoundListEmptyField>))]
internal sealed class BoundListEmptyField : IChoice
{
    internal static readonly BoundListEmptyField Null = new("null");
    internal static readonly BoundListEmptyField EmptyText = new("emptyText");

    private BoundListEmptyField(string text)
    {
        Text = text;
    }

    public string Text { get; }
}

[JsonConverter(typeof(ChoiceConverter<BoundWhiteSpace>))]
internal sealed class BoundWhiteSpace : IChoice
{
    internal static readonly BoundWhiteSpace Empty = new("empty");
    internal static readonly BoundWhiteSpace Kept = new("kept");

    private BoundWhiteSpace(string text)
    {
        Text = text;
    }

    public string Text { get; }
}

internal sealed class RuleGroup
{
    internal RuleGroup(IReadOnlyList<RegistrationStep> path, FnExpression when, IReadOnlyList<RuleField> fields, IReadOnlyList<RuleGroup> groups)
    {
        Path = path;
        When = when;
        Fields = fields;
        Groups = groups;
    }

    public IReadOnlyList<RegistrationStep> Path { get; }

    public FnExpression When { get; }

    public IReadOnlyList<RuleField> Fields { get; }

    public IReadOnlyList<RuleGroup> Groups { get; }
}

internal sealed class RuleField
{
    internal RuleField(IReadOnlyList<RegistrationStep> path, IReadOnlyList<RuleTest> tests)
    {
        Path = path;
        Tests = tests;
    }

    public IReadOnlyList<RegistrationStep> Path { get; }

    public IReadOnlyList<RuleTest> Tests { get; }
}

internal sealed class RuleTest
{
    internal RuleTest(FnExpression check, FnExpression when, string message)
    {
        Check = check;
        When = when;
        Message = message;
    }

    public FnExpression Check { get; }

    public FnExpression When { get; }

    public string Message { get; }
}
