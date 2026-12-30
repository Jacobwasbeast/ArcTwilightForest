using System.Globalization;
using Arc.Api.Registries;
using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Racks;

internal sealed class DryingRecipe
{
    private readonly Item _item;
    private readonly Tag<Item> _tag;
    private readonly Item _result;
    private readonly int _count;

    internal DryingRecipe(JsonValue json)
    {
        JsonValue ingredient = json.Members["ingredient"];
        if (ingredient.Members.TryGetValue("tag", out JsonValue tag))
            _tag = TagRegistry.Item(new Identifier(tag.Text));
        else
            _item = FindItem(ingredient);
        JsonValue result = json.Members["result"];
        _result = FindItem(result);
        _count = result.Members.TryGetValue("count", out JsonValue count) ? ReadInt(count) : 1;
        Ticks = ReadInt(json.Members["dryingtime"]);
    }

    internal int Ticks { get; }

    internal bool Matches(ItemInstance stack) =>
        _tag == null ? stack.GetItem() == _item : _tag.Contains(stack.GetItem());

    internal ItemInstance MakeResult() => new(_result, _count, 0);

    private static Item FindItem(JsonValue json) => Registry.Items.Get(new Identifier(json.Members["item"].Text));

    private static int ReadInt(JsonValue json) => int.Parse(json.Text, CultureInfo.InvariantCulture);
}
