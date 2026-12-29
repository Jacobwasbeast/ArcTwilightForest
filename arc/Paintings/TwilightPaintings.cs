using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using ConsolesForever.Items;

namespace ArcTwilightForest.Paintings;

internal static class TwilightPaintings
{
    private const float Width = 0.5f;
    private const int Range = 160;

    internal static EntityType<MagicPaintingEntity> EntityType { get; private set; }
    internal static Item Item { get; private set; }

    internal static void Register()
    {
        EntityType = Registry.Register(Registry.EntityTypes, TwilightForestMod.Id + ":magic_painting",
            ArcEntityTypeBuilder.Create<MagicPaintingEntity>(SpawnGroup.Misc,
                    (type, level) => new MagicPaintingEntity(level))
                .Dimensions(EntityDimensions.Fixed(Width, Width)).TrackRangeBlocks(Range)
                .TrackedUpdateRate(int.MaxValue).ForceTrackedVelocityUpdates(false).Build());
        MagicPaintingEntity.DefineData();
        Item = Registry.Register(Registry.Items, TwilightForestMod.Id + ":magic_painting", new MagicPaintingItem());
    }
}
