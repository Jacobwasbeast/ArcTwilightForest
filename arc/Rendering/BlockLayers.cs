using Arc.Api.Client.Rendering;
using ArcTwilightForest.Building;
using ArcTwilightForest.Bushes;
using ArcTwilightForest.Candles;
using ArcTwilightForest.Castle;
using ArcTwilightForest.Clouds;
using ArcTwilightForest.Fields;
using ArcTwilightForest.Giants;
using ArcTwilightForest.HollowLogs;
using ArcTwilightForest.Ironwork;
using ArcTwilightForest.Jars;
using ArcTwilightForest.Miniatures;
using ArcTwilightForest.Mushrooms;
using ArcTwilightForest.Ominous;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Portals;
using ArcTwilightForest.Reactor;
using ArcTwilightForest.Ropes;
using ArcTwilightForest.Thorns;
using ArcTwilightForest.Threads;
using ArcTwilightForest.Tower;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Uncrafting;
using ArcTwilightForest.Woods;

namespace ArcTwilightForest.Rendering;

internal static class BlockLayers
{
    internal static void Register()
    {
        BlockRenderLayerMap layers = BlockRenderLayerMap.Instance;
        foreach (WoodSet set in new[] { TwilightWoods.Time, TwilightWoods.Transformation, TwilightWoods.Sorting })
            layers.PutBlocks(RenderLayer.GetCutout(), set.Door, set.Trapdoor);
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightThreads.RedThread, TwilightMasonry.PinkRunes,
            TwilightMasonry.YellowRunes, TwilightMasonry.BlueRunes, TwilightMasonry.VioletRunes);
        layers.PutBlocks(RenderLayer.GetCutoutMipped(), TwilightTrees.OakLeaves, TwilightTrees.CanopyLeaves,
            TwilightTrees.MangroveLeaves, TwilightTrees.DarkLeaves, TwilightTrees.HardenedDarkLeaves,
            TwilightTrees.RainbowOakLeaves, TwilightTrees.TimeLeaves, TwilightTrees.TransformationLeaves,
            TwilightTrees.MiningLeaves, TwilightTrees.SortingLeaves, TwilightTrees.BeanstalkLeaves,
            TwilightThorns.Leaves, TwilightGiants.Leaves);
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightTrees.Saplings.ToArray());
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightPlants.Cutouts.ToArray());
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightThorns.Cutouts);
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightMushrooms.Mushgloom, TwilightMushrooms.PottedMushgloom);
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightBushes.All.ToArray());
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightJars.FireflySpawner);
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightMasonry.CanopyWindow, TwilightMasonry.CanopyPane,
            TwilightIronwork.Ladder, TwilightIronwork.Fence, TwilightRopes.Rope);
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightHollowLogs.All);
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightDevices.All);
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightReactor.Reactor, TwilightUncrafting.Table);
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightCastle.YellowDoor, TwilightCastle.VioletDoor,
            TwilightCastle.PinkDoor, TwilightCastle.BlueDoor);
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightMiniatures.Portal, TwilightMiniatures.NagaCourtyard,
            TwilightMiniatures.LichTower, TwilightMiniatures.Labyrinth, TwilightMiniatures.DarkTower);
        layers.PutBlocks(RenderLayer.GetCutout(), TwilightCandles.Candelabra, TwilightOminous.Fire);
        foreach (CandleColour colour in CandleColour.All)
            layers.PutBlocks(RenderLayer.GetCutout(), colour.Candle);
        layers.PutBlocks(RenderLayer.GetTranslucent(), TwilightReactor.Debris);
        layers.PutBlocks(RenderLayer.GetTranslucent(), TwilightFields.Violet, TwilightFields.Pink,
            TwilightFields.Orange, TwilightFields.Green, TwilightFields.Blue);
        layers.PutBlocks(RenderLayer.GetTranslucent(), TwilightMasonry.AuroraGlass, TwilightMasonry.MazeSlime,
            TwilightClouds.Wispy, TwilightPortals.Portal);
    }
}
