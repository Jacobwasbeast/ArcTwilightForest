using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class CrumblingBlock : BlockChange
{
    private readonly float _chance;
    private readonly Block _only;

    internal CrumblingBlock(float chance, Block only = null)
    {
        _chance = chance;
        _only = only;
    }

    internal override BlockState Change(Level level, BlockPos pos, BlockState state) =>
        (_only == null || state.GetBlock() == _only) && MakeRandom(pos, 1).NextFloat() < _chance ? null : state;
}
