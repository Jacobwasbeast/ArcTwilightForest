using Arc;
using ArcTwilightForest.Feats;
using ArcTwilightForest.Travellers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(ItemInstance))]
public static class CraftedItemHooks
{
    [Inject("OnCraftedBy", At.Head)]
    public static void NoteCraft(ItemInstance self, Level level, Player player, int amount, ref CallbackInfo ci)
    {
        if (level.IsClientSide || self.IsEmpty())
            return;
        ItemClues.Crafted.Note(player, self.GetItem());
        if (Upgrade.HasAny(self))
            GearFeats.GearImproved.Give(player);
    }
}
