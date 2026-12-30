using System;
using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Items.Brewing;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Brewing;

internal sealed class PotionLimit
{
    private const string PotionsKey = "potions";

    private readonly Potion[] _potions;

    private PotionLimit(Potion[] potions) => _potions = potions;

    internal static PotionLimit Read(JsonValue json)
    {
        if (!json.Members.TryGetValue(PotionsKey, out JsonValue names))
            return new PotionLimit(Array.Empty<Potion>());
        var potions = new Potion[names.Items.Count];
        for (int i = 0; i < potions.Length; ++i)
            potions[i] = Potion.ByName(names.Items[i].Text) ??
                         throw new FormatException("Unknown potion " + names.Items[i].Text);
        return new PotionLimit(potions);
    }

    internal void Fill(IEnumerable<ItemInstance> ingredients)
    {
        if (_potions.Length == 0)
            return;
        foreach (ItemInstance ingredient in ingredients)
            if (ingredient.GetItem() == Items.Potion)
                PotionUtils.SetPotion(ingredient, _potions[0]);
    }

    internal bool Allows(CraftingContainer grid)
    {
        for (uint i = 0; i < grid.GetContainerSize(); ++i)
        {
            ItemInstance stack = grid.GetItem(i);
            if (stack.GetItem() == Items.Potion && Array.IndexOf(_potions, PotionUtils.GetPotion(stack)) < 0)
                return false;
        }

        return true;
    }
}
