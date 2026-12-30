using Arc.Api.Recipes;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcTwilightForest.Cloth;

internal sealed class ShroudRecipe : SpecialCraftingRecipe
{
    private readonly Item _cloth;

    internal ShroudRecipe(Item cloth) => _cloth = cloth;

    public override bool Matches(CraftingContainer craftingContainer, Level level)
    {
        int cloths = 0;
        int filled = 0;
        for (uint i = 0; i < craftingContainer.GetContainerSize(); ++i)
        {
            ItemInstance stack = craftingContainer.GetItem(i);
            if (stack.IsEmpty())
                continue;
            ++filled;
            if (stack.GetItem() == _cloth)
                ++cloths;
        }

        return cloths == 1 && filled == 2 && !FindWearable(craftingContainer).IsEmpty();
    }

    public override ItemInstance Assemble(CraftingContainer craftingContainer) =>
        Shroud.Cover(FindWearable(craftingContainer));

    private static ItemInstance FindWearable(CraftingContainer grid)
    {
        for (uint i = 0; i < grid.GetContainerSize(); ++i)
            if (Shroud.CanCover(grid.GetItem(i)))
                return grid.GetItem(i);
        return ItemInstance.Empty;
    }
}
