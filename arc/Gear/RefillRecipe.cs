using System;
using Arc.Api.Recipes;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcTwilightForest.Gear;

internal sealed class RefillRecipe : SpecialCraftingRecipe
{
    private readonly Func<Item, bool> _isTool;
    private readonly Item _filler;
    private readonly int _usesEach;
    private readonly int _mostFillers;

    internal RefillRecipe(Func<Item, bool> isTool, Item filler, int usesEach, int mostFillers)
    {
        _isTool = isTool;
        _filler = filler;
        _usesEach = usesEach;
        _mostFillers = mostFillers;
    }

    public override bool Matches(CraftingContainer craftingContainer, Level level)
    {
        int tools = 0;
        int fillers = 0;
        for (uint i = 0; i < craftingContainer.GetContainerSize(); ++i)
        {
            ItemInstance stack = craftingContainer.GetItem(i);
            if (stack.IsEmpty())
                continue;
            if (stack.GetItem() == _filler)
                ++fillers;
            else if (_isTool(stack.GetItem()) && stack.AuxValue > 0)
                ++tools;
            else
                return false;
        }

        return tools == 1 && fillers > 0 && fillers <= _mostFillers;
    }

    public override ItemInstance Assemble(CraftingContainer craftingContainer)
    {
        ItemInstance tool = ItemInstance.Empty;
        int fillers = 0;
        for (uint i = 0; i < craftingContainer.GetContainerSize(); ++i)
        {
            ItemInstance stack = craftingContainer.GetItem(i);
            if (stack.IsEmpty())
                continue;
            if (stack.GetItem() == _filler)
                ++fillers;
            else
                tool = stack.Copy();
        }

        tool.AuxValue = Math.Max(0, tool.AuxValue - fillers * _usesEach);
        return tool;
    }
}
