using Arc.Api.Client.Rendering;
using ArcTwilightForest.Building;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Trees;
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
        layers.PutBlocks(RenderLayer.GetCutoutMipped(), TwilightTrees.OakLeaves, TwilightTrees.CanopyLeaves,
            TwilightTrees.MangroveLeaves, TwilightTrees.DarkLeaves, TwilightTrees.HardenedDarkLeaves,
            TwilightTrees.RainbowOakLeaves, TwilightTrees.TimeLeaves, TwilightTrees.TransformationLeaves,
            TwilightTrees.MiningLeaves, TwilightTrees.SortingLeaves);
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightTrees.Saplings.ToArray());
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightPlants.Cutouts.ToArray());
    }
}
