using System.Collections.Generic;
using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcTwilightForest.Woods.Chests;

internal static class WoodChests
{
    private const float Hardness = 2.5f;
    private const int Fuel = 300;

    internal static List<WoodChestBlock> All { get; } = new();

    internal static void Register(WoodSet wood)
    {
        Add(wood.Species, wood.Species.Name + "_chest", false);
        Add(wood.Species, wood.Species.Name + "_trapped_chest", true);
    }

    private static void Add(WoodSpecies wood, string name, bool isTrapped)
    {
        WoodChestBlock chest = BuildingBlocks.Add(name, new WoodChestBlock(wood, isTrapped),
            ArcBlockSettings.Of(Material.Wood, wood.Planks).Strength(Hardness).Sounds(SoundType.Wood)
                .BreakByTool(ArcToolTags.Axes).NonOpaque());
        FuelRegistry.Instance.Add(Item.ByBlock(chest), Fuel);
        All.Add(chest);
    }
}
