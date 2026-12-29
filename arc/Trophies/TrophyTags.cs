using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Trophies;

internal static class TrophyTags
{
    internal static Tag<Block> WakesPedestals { get; } =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":trophy_pedestal_activation_blocks"));
}
