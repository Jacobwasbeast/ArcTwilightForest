using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;

namespace ArcTwilightForest.Cloth;

internal sealed class ShroudSmithing : SmithingRecipe
{
    internal ShroudSmithing(Item cloth) : base(Shroud.FindWearables(), new List<Item> { cloth }, cloth)
    {
    }

    public override ItemInstance Assemble(ItemInstance input, ItemInstance addition) =>
        Shroud.IsOn(input) ? ItemInstance.Empty : Shroud.Cover(input);
}
