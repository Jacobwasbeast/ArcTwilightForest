using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Server.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Combat;

internal static class GlassShards
{
    private const int Count = 20;
    private const float Half = 0.5f;

    internal static void Scatter(LivingEntity target)
    {
        if (target.Level is not ServerLevel level)
            return;
        double middle = target.Y + target.BbHeight * Half;
        level.SendParticles(ParticleType.ParticleBlockCrack, false, target.X, middle, target.Z, Count,
            target.BbWidth * Half, target.BbHeight * Half, target.BbWidth * Half, 0.0,
            new[] { Block.GetStateId(GameBlocks.WhiteStainedGlass.DefaultBlockState) });
    }
}
