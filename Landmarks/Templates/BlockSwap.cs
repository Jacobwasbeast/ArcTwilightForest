using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class BlockSwap : BlockChange
{
    private readonly Block _from;
    private readonly Block _to;

    internal BlockSwap(string from, string to)
    {
        _from = NamedBlocks.Get(from).GetBlock();
        _to = NamedBlocks.Get(to).GetBlock();
    }

    internal override BlockState Change(Level level, BlockPos pos, BlockState state) =>
        state.GetBlock() == _from ? BlockShapes.Copy(state, _to) : state;
}
