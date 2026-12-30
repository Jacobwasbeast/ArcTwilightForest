using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class AgedMasonry : BlockChange
{
    private readonly int _salt;
    private readonly Dictionary<Block, Block[]> _aged = new();

    private AgedMasonry(int salt) => _salt = salt;

    internal static AgedMasonry Cobblestone { get; } = new AgedMasonry(2)
        .With(GameBlocks.Cobblestone, GameBlocks.MossyCobblestone)
        .With(GameBlocks.StoneStairs, GameBlocks.MossyCobblestoneStairs)
        .With(GameBlocks.CobblestoneSlab, GameBlocks.MossyCobblestoneSlab)
        .With(GameBlocks.CobblestoneWall, GameBlocks.MossyCobblestoneWall);

    internal static AgedMasonry StoneBricks { get; } = new AgedMasonry(3)
        .With(GameBlocks.StoneBricks, GameBlocks.MossyStoneBricks, GameBlocks.CrackedStoneBricks)
        .With(GameBlocks.StoneBrickStairs, GameBlocks.MossyStoneBrickStairs)
        .With(GameBlocks.StoneBrickSlab, GameBlocks.MossyStoneBrickSlab)
        .With(GameBlocks.StoneBrickWall, GameBlocks.MossyStoneBrickWall);

    internal override BlockState Change(Level level, BlockPos pos, BlockState state)
    {
        if (!_aged.TryGetValue(state.GetBlock(), out Block[] looks))
            return state;
        Random random = MakeRandom(pos, _salt);
        return random.NextBoolean() ? BlockShapes.Copy(state, looks[random.NextInt(looks.Length)]) : state;
    }

    private AgedMasonry With(Block block, params Block[] looks)
    {
        _aged.Add(block, looks);
        return this;
    }
}
