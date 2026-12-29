using Arc.Api.Client.Rendering;
using ArcTwilightForest.Building;
using ArcTwilightForest.Woods;

namespace ArcTwilightForest.Rendering;

internal static class BlockLayers
{
    internal static void Register()
    {
        BlockRenderLayerMap layers = BlockRenderLayerMap.Instance;
        foreach (WoodSet set in new[] { TwilightWoods.Time, TwilightWoods.Transformation, TwilightWoods.Sorting })
            layers.PutBlocks(RenderLayer.GetCutout(), set.Door, set.Trapdoor);
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightMasonry.PinkRunes, TwilightMasonry.YellowRunes,
            TwilightMasonry.BlueRunes, TwilightMasonry.VioletRunes);
    }
}
