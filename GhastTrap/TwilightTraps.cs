using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Core;


namespace ArcTwilightForest.GhastTrap;

internal static class TwilightTraps
{
    private const float Hardness = 10.0f;
    private const float Resistance = 6.0f;

    internal static BlockEntityType<GhastTrapBlockEntity> GhastTrapType { get; private set; }
    internal static ParticleType Beam { get; private set; }

    internal static void Register()
    {
        Block trap = BuildingBlocks.Add("ghast_trap", new GhastTrapBlock(),
            ArcBlockSettings.Of(Material.Wood, MaterialColor.Sand).Strength(Hardness, Resistance)
                .Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes).BreakByHand(false));
        GhastTrapType = TwilightRegistry.AddType("ghast_trap", () => new GhastTrapBlockEntity(), trap);
        Beam = TwilightRegistry.AddParticle("ghast_trap");
    }
}
