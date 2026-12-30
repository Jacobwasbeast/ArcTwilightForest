using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Jars;

public sealed class FireflyJarBlock : CritterJarBlock
{
    private const int SparksPerTick = 2;

    internal FireflyJarBlock(Block critter, Block defaultLid) : base(critter, defaultLid)
    {
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        for (int i = 0; i < SparksPerTick; ++i)
            JarSparks.Show(level, pos, random);
    }
}
