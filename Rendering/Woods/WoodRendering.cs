using ArcTwilightForest.Woods;
using ArcTwilightForest.Woods.Boats;

namespace ArcTwilightForest.Rendering.Woods;

internal static class WoodRendering
{
    private const string Art = TwilightForestMod.Id + ":item/";

    internal static void Register()
    {
        SignArt.Register();
        WoodChestDrawing.Register();
        foreach (WoodSet set in TwilightWoods.All)
            LayeredItemIcons.Register(WoodBoats.GetItem(new BoatBuild(set, true)), Art + "boat_chest",
                Art + set.Species.Name + "_chest_boat");
    }
}
