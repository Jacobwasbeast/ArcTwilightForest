using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class CrumblingBlock : BlockChange
{
    private readonly Block _block;
    private readonly float _chance;

    internal CrumblingBlock(Block block, float chance)
    {
        _block = block;
        _chance = chance;
    }

    internal override BlockState Change(Level level, BlockPos pos, BlockState state) =>
        state.GetBlock() == _block && MakeRandom(pos, 1).NextFloat() < _chance ? null : state;
}
