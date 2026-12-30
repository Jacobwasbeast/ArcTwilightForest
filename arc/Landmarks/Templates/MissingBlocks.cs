using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class MissingBlocks : BlockChange
{
    private const int Salt = 7;

    private readonly float _chance;
    private readonly Block _kept;

    internal MissingBlocks(float chance, Block kept)
    {
        _chance = chance;
        _kept = kept;
    }

    internal override BlockState Change(Level level, BlockPos pos, BlockState state) =>
        state.GetBlock() != _kept && MakeRandom(pos, Salt).NextFloat() < _chance ? null : state;
}
