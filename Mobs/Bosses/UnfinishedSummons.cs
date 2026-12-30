using ArcTwilightForest.Castle;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Bosses;

internal sealed class UnfinishedSummons : BossSummons
{
    internal UnfinishedSummons() : base(level => new PlateauBoss(level), TwilightCastle.Annihilate)
    {
    }

    internal override bool Summon(Level level, BlockPos pos) => false;
}
