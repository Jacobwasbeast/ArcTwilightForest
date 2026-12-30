using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Sliders;

internal static class TwilightSliders
{
    private const float Hardness = 2.0f;
    private const float Resistance = 10.0f;
    private const int Range = 80;

    internal static Block Slider { get; private set; }
    internal static EntityType<SlidingTrap> TrapType { get; private set; }

    internal static void Register()
    {
        Slider = BuildingBlocks.Add("slider", new SliderBlock(),
            ArcBlockSettings.Of(Material.Metal, MaterialColor.Dirt).Strength(Hardness, Resistance).NonOpaque());
        TrapType = Registry.Register(Registry.EntityTypes, TwilightForestMod.Id + ":slider",
            ArcEntityTypeBuilder.Create<SlidingTrap>(SpawnGroup.Misc, (type, level) => new SlidingTrap(level))
                .Dimensions(EntityDimensions.Fixed(SlidingTrap.Width, SlidingTrap.Width)).TrackRangeBlocks(Range)
                .TrackedUpdateRate(1).ForceTrackedVelocityUpdates(true).Build());
        SlidingTrap.DefineData();
    }
}
