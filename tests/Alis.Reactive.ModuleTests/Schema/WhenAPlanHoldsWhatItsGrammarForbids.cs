using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using Json.Schema;
using NUnit.Framework;

namespace Alis.Reactive.ModuleTests.Schema;

[TestFixture]
public sealed class WhenAPlanHoldsWhatItsGrammarForbids
{
    private const string ALive = "{\"validator\":\"admission\",\"ruleSet\":\"\",\"body\":{\"kind\":\"lit\",\"value\":null}}";

    private const string AContainer = "{\"model\":\"admission\",\"prefix\":{\"name\":\"\",\"path\":[]},\"summary\":\"admission-summary\",\"live\":[";

    private static readonly JsonObject Contract = JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "plan.schema.json")))!.AsObject();

    [TestCase("AsExpression", "{\"kind\":\"as\",\"expr\":{\"kind\":\"lit\",\"value\":\"7\"},\"shape\":{\"kind\":\"any\"}}")]
    [TestCase("NullableShape", "{\"kind\":\"nullable\",\"inner\":{\"kind\":\"nullable\",\"inner\":{\"kind\":\"boolean\"}}}")]
    [TestCase("Container", AContainer + ALive + "," + ALive + "]}")]
    [TestCase("StatusRoute", "{\"status\":200,\"kind\":\"none\",\"do\":[]}")]
    [TestCase("LiveEnumValue", "{\"held\":{\"day\":1},\"live\":\"monday\",\"number\":0}")]
    public void the_contract_refuses_the_node(string node, string written)
        => Assert.That(Holds(node, written), Is.False);

    [TestCase("AsExpression", "{\"kind\":\"as\",\"expr\":{\"kind\":\"lit\",\"value\":\"7\"},\"shape\":{\"kind\":\"boolean\"}}")]
    [TestCase("NullableShape", "{\"kind\":\"nullable\",\"inner\":{\"kind\":\"boolean\"}}")]
    [TestCase("Container", AContainer + ALive + "]}")]
    [TestCase("StatusRoute", "{\"status\":404,\"kind\":\"none\",\"do\":[]}")]
    [TestCase("LiveEnumValue", "{\"held\":\"Monday\",\"live\":\"monday\",\"number\":0}")]
    public void the_contract_takes_the_node_one_fact_away(string node, string written)
        => Assert.That(Holds(node, written), Is.True);

    private static bool Holds(string node, string written)
    {
        var contract = Contract.DeepClone().AsObject();
        contract["$ref"] = "#/$defs/" + node;
        using var document = JsonDocument.Parse(written);
        return JsonSchema.FromText(contract.ToJsonString()).Evaluate(document.RootElement).IsValid;
    }
}
