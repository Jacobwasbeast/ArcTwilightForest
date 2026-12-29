using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Plants;

public sealed class UnripeTrollberBlock : TrollRootBlock
{
    private const int RipeningLight = 6;

    private readonly Block _ripe;

    internal UnripeTrollberBlock(Block ripe)
    {
        _ripe = ripe;
        SetTicking(true);
    }

    public override void RandomTick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.GetRawBrightness(pos) >= RipeningLight)
            level.SetBlockAndUpdate(pos, _ripe.DefaultBlockState);
    }
}
