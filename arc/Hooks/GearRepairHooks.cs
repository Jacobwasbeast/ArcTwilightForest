using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(RepairItemRecipe))]
public static class GearRepairHooks
{
    [Inject("Matches", At.Head)]
    public static void Matching(RepairItemRecipe self, CraftingContainer craftingContainer, Level level,
        ref CallbackInfo ci, ref bool result)
    {
        for (uint i = 0; i < craftingContainer.GetContainerSize(); ++i)
        {
            if (craftingContainer.GetItem(i).GetItem() is not TravellersItem)
                continue;
            result = false;
            ci.Cancel();
            return;
        }
    }
}
