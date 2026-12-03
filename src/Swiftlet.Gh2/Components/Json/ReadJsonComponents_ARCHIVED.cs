using System.Text.Json.Nodes;
using Grasshopper2.Components;
using Grasshopper2.Parameters;
using Grasshopper2.UI;
using Grasshopper2.UI.Icon;
using GrasshopperIO;
using Swiftlet.Core.Json;
using Swiftlet.Gh2.Icons;
using Swiftlet.Gh2.Parameters;

namespace Swiftlet.Gh2.Components.Json;

// Counterparts of the archived GH1 Read JSON Array/Object (the original GH1 GUIDs migrate here). They keep
// Swiftlet 0.3.3's handling of JSON null items: GH1 0.3.3 output an invalid, empty token for them, which in
// GH2 is an empty (null) slot. The list keeps its length, so items stay aligned with the input and the keys.

/// <summary>Values plus a null mask for <c>SetTwig</c>: JSON null items become empty slots.</summary>
internal static class LegacyJsonNullSlots
{
    public static (JsonToken[] Values, bool[] Nulls) From(IReadOnlyList<JsonNode?> nodes)
    {
        var values = new JsonToken[nodes.Count];
        var nulls = new bool[nodes.Count];
        for (int i = 0; i < nodes.Count; i++)
        {
            if (nodes[i] is null)
            {
                nulls[i] = true;
                values[i] = JsonToken.Null;
            }
            else
            {
                values[i] = new JsonToken(nodes[i]);
            }
        }

        return (values, nulls);
    }
}

[Obsolete("Archived legacy component. Use the current Read JSON Array component, which outputs JSON null items as JSON null tokens.")]
[IoId(ComponentIds.ReadJsonArrayArchived)]
public sealed class ReadJsonArrayComponent_ARCHIVED : Component
{
    public ReadJsonArrayComponent_ARCHIVED()
        : base(Palette.Entry(nameof(ReadJsonArrayComponent_ARCHIVED), "Read JSON Array", "Read a JSON Array into a series of searchable JSON objects", JsonComponentSupport.Tab, "4. Read JSON").WithRank(Rank.Hidden)) { }

    public ReadJsonArrayComponent_ARCHIVED(IReader reader) : base(reader) { }

    protected override IIcon IconInternal => SwiftletIcons.For(GetType()) ?? base.IconInternal;

    protected override void AddInputs(InputAdder inputs) =>
        inputs.Add(new JsonNodeParameter("Array", "JA", "JSON Array to be broken down into individual JSON objects"));

    protected override void AddOutputs(OutputAdder outputs) =>
        outputs.Add(new JsonNodeParameter("JTokens", "JT", "JSON tokens as list", Access.Twig));

    protected override void Process(IDataAccess access)
    {
        access.GetItem(0, out JsonToken token);
        if (token.ToNode() is not JsonArray array)
        {
            access.AddWarning("Input token is not an array", "Read JSON Array expects a JSON array.");
            return;
        }

        var (values, nulls) = LegacyJsonNullSlots.From(array.ToList());
        access.SetTwig(0, values, null, nulls);
    }
}

[Obsolete("Archived legacy component. Use the current Read JSON Object component, which outputs JSON null items as JSON null tokens.")]
[IoId(ComponentIds.ReadJsonObjectArchived)]
public sealed class ReadJsonObjectComponent_ARCHIVED : Component
{
    public ReadJsonObjectComponent_ARCHIVED()
        : base(Palette.Entry(nameof(ReadJsonObjectComponent_ARCHIVED), "Read JSON Object", "Get all keys and values from JObject", JsonComponentSupport.Tab, "4. Read JSON").WithRank(Rank.Hidden)) { }

    public ReadJsonObjectComponent_ARCHIVED(IReader reader) : base(reader) { }

    protected override IIcon IconInternal => SwiftletIcons.For(GetType()) ?? base.IconInternal;

    protected override void AddInputs(InputAdder inputs) =>
        inputs.Add(new JsonNodeParameter("JObject", "JO", "JObject to get the keys and values from"));

    protected override void AddOutputs(OutputAdder outputs)
    {
        outputs.AddText("Keys", "K", "JObject keys", Access.Twig);
        outputs.Add(new JsonNodeParameter("JTokens", "JT", "Parsed JSON Tokens", Access.Twig));
    }

    protected override void Process(IDataAccess access)
    {
        access.GetItem(0, out JsonToken token);
        // GH1 throws here (empty outputs); match it.
        if (token.ToNode() is not JsonObject obj)
            throw new InvalidOperationException("Input is not a JObject");

        var keys = new List<string>();
        var nodes = new List<JsonNode?>();
        foreach (KeyValuePair<string, JsonNode?> pair in obj)
        {
            keys.Add(pair.Key);
            nodes.Add(pair.Value);
        }

        var (values, nulls) = LegacyJsonNullSlots.From(nodes);
        access.SetTwig(0, keys.ToArray());
        access.SetTwig(1, values, null, nulls);
    }
}
