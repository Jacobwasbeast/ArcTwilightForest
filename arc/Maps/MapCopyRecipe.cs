using Arc.Api.Recipes;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcTwilightForest.Maps;

internal sealed class MapCopyRecipe : SpecialCraftingRecipe
{
    private readonly Item _map;
    private readonly Item _blank;

    internal MapCopyRecipe(Item map, Item blank)
    {
        _map = map;
        _blank = blank;
    }

    public override bool Matches(CraftingContainer craftingContainer, Level level) =>
        Count(craftingContainer, out ItemInstance map) > 0 && !map.IsEmpty();

    public override ItemInstance Assemble(CraftingContainer craftingContainer)
    {
        int blanks = Count(craftingContainer, out ItemInstance map);
        ItemInstance copies = map.Copy();
        copies.SetCount(blanks + 1);
        return copies;
    }

    private int Count(CraftingContainer craftingContainer, out ItemInstance map)
    {
        map = ItemInstance.Empty;
        int blanks = 0;
        for (uint i = 0; i < craftingContainer.GetContainerSize(); ++i)
        {
            ItemInstance stack = craftingContainer.GetItem(i);
            if (stack.IsEmpty())
                continue;
            if (stack.GetItem() == _blank)
                ++blanks;
            else if (stack.GetItem() == _map && map.IsEmpty())
                map = stack;
            else
                return 0;
        }

        return blanks;
    }
}
