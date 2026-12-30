using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Mobs;

internal sealed class MobTag
{
    private readonly Tag<Identifier> _tag;

    private MobTag(Identifier id) => _tag = TagRegistry.EntityType(id);

    internal static MobTag Bosses { get; } = new(new Identifier("c", "bosses"));
    internal static MobTag LichPrey { get; } = new(TwilightRegistry.Id("lich_poppables"));
    internal static MobTag Fleshless { get; } = new(TwilightRegistry.Id("lifedrain_drops_no_flesh"));
    internal static MobTag Hunted { get; } = new(TwilightRegistry.Id("hunted"));
    internal static MobTag ObstructingRides { get; } = new(TwilightRegistry.Id("rides_obstruct_snatching"));

    internal bool Contains(Entity entity) => _tag.Contains(new Identifier(entity.GetEncodeId()));
}
