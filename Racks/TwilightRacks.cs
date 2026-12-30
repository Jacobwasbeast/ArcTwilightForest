using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using Arc.Api.Resource;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Core;

namespace ArcTwilightForest.Racks;

internal static class TwilightRacks
{
    private const float Hardness = 1.0f;
    private const float Resistance = 1.5f;
    private const int Ignition = 5;
    private const int Burning = 20;

    private static readonly string[] s_overworldWoods = { "oak", "spruce", "birch", "jungle", "acacia", "dark_oak" };
    private static readonly string[] s_netherWoods = { "crimson", "warped" };

    internal static BlockEntityType<DryingRackBlockEntity> Type { get; private set; }
    internal static ParticleType Haze { get; private set; }

    internal static void Register()
    {
        Haze = TwilightRegistry.AddParticle("drying_rack");
        ResourceManagerHelper.Get(ResourceType.ServerData).RegisterReloadListener(new DryingRecipes());
        var racks = new List<Block>();
        foreach (string wood in s_overworldWoods)
            racks.Add(AddBurning(wood, MaterialColor.Wood));
        foreach (string wood in s_netherWoods)
            racks.Add(Add(wood, MaterialColor.Wood));
        foreach (WoodSet set in TwilightWoods.All)
            racks.Add(AddBurning(set.Species.Name, set.Species.Planks));
        Type = TwilightRegistry.AddType("drying_rack", () => new DryingRackBlockEntity(), racks.ToArray());
    }

    private static Block AddBurning(string wood, MaterialColor color)
    {
        Block rack = Add(wood, color);
        FlammableBlockRegistry.GetDefaultInstance().Add(rack, Ignition, Burning);
        return rack;
    }

    private static Block Add(string wood, MaterialColor color) =>
        BuildingBlocks.Add(wood + "_drying_rack", new DryingRackBlock(), ArcBlockSettings.Of(Material.Wood, color)
            .Strength(Hardness, Resistance).Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes).NonOpaque());
}
