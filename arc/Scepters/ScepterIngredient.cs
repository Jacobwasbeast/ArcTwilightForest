using System;
using System.Collections.Generic;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Items.Brewing;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Scepters;

internal sealed class ScepterIngredient
{
    private const string ItemKey = "item";
    private const string PotionsKey = "potions";

    private readonly Item _item;
    private readonly List<Potion> _potions = new();

    internal ScepterIngredient(JsonValue json)
    {
        _item = Registry.Items.Get(new Identifier(json.Members[ItemKey].Text));
        if (!json.Members.TryGetValue(PotionsKey, out JsonValue potions))
            return;
        foreach (JsonValue potion in potions.Items)
            _potions.Add(Potion.ByName(potion.Text) ?? throw new FormatException("Unknown potion " + potion.Text));
    }

    internal bool Matches(ItemInstance stack) => !stack.IsEmpty() && stack.GetItem() == _item &&
                                                 (_potions.Count == 0 ||
                                                  _potions.Contains(PotionUtils.GetPotion(stack)));
}
