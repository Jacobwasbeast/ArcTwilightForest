using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs;

internal static class MobRegistry
{
    private const int Range = 80;
    private const int Updates = 3;

    internal static ArcEntityTypeBuilder<T> Build<T>(SpawnGroup group, EntityType<T>.EntityFactory create,
        float width, float height) where T : Mob
    {
        return ArcEntityTypeBuilder.Create(group, create).Dimensions(EntityDimensions.Changing(width, height))
            .TrackRangeBlocks(Range).TrackedUpdateRate(Updates).ForceTrackedVelocityUpdates(true);
    }

    internal static MobKind Add<T>(string name, ArcEntityTypeBuilder<T> builder, MobVoice voice) where T : Mob
    {
        EntityType<T> type = Registry.Register(Registry.EntityTypes, TwilightForestMod.Id + ":" + name,
            builder.Build());
        return new MobKind(name, type, voice);
    }

    internal static MobKind Add<T>(string name, ArcEntityTypeBuilder<T> builder, MobVoice voice, int shell,
        int spots) where T : Mob
    {
        MobKind kind = Add(name, builder, voice);
        TwilightRegistry.AddItem(name + "_spawn_egg", new ArcSpawnEggItem(kind.Type, shell, spots),
            TwilightShelves.Items);
        return kind;
    }
}
