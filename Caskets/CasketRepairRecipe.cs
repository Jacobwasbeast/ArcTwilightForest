using ArcTwilightForest.Charms;
using ArcTwilightForest.Caskets;
using Arc.Api.Recipes;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcTwilightForest.Caskets;

internal sealed class CasketRepairRecipe : SpecialCraftingRecipe
{
    public override bool Matches(CraftingContainer craftingContainer, Level level)
    {
        bool hasCharm = false;
        bool hasCasket = false;
        for (uint i = 0; i < craftingContainer.GetContainerSize(); ++i)
        {
            ItemInstance stack = craftingContainer.GetItem(i);
            if (stack.IsEmpty())
                continue;
            if (!hasCharm && stack.GetItem() == TwilightCharms.KeepAll)
                hasCharm = true;
            else if (!hasCasket && CasketBurial.IsCasket(stack) && KeepsakeCasketBlock.GetWear(stack) > 0)
                hasCasket = true;
            else
                return false;
        }

        return hasCharm && hasCasket;
    }

    public override ItemInstance Assemble(CraftingContainer craftingContainer)
    {
        for (uint i = 0; i < craftingContainer.GetContainerSize(); ++i)
        {
            if (!CasketBurial.IsCasket(craftingContainer.GetItem(i)))
                continue;
            ItemInstance repaired = craftingContainer.GetItem(i).Copy();
            repaired.SetCount(1);
            KeepsakeCasketBlock.SetWear(repaired, KeepsakeCasketBlock.GetWear(repaired) - 1);
            return repaired;
        }

        return ItemInstance.Empty;
    }
}
