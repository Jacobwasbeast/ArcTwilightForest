using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;
namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class InfestedMasonry : BlockChange
{
    private const int Salt = 2;
    private const int SeedLift = 10;
    private const float Chance = 1.0f / 12.0f;

    private readonly Dictionary<Block, Block> _infested = new()
    {
        { GameBlocks.Stone, GameBlocks.InfestedStone },
        { GameBlocks.Cobblestone, GameBlocks.InfestedCobblestone },
        { GameBlocks.StoneBricks, GameBlocks.InfestedStoneBricks },
        { GameBlocks.MossyStoneBricks, GameBlocks.InfestedMossyStoneBricks },
        { GameBlocks.CrackedStoneBricks, GameBlocks.InfestedCrackedStoneBricks },
        { GameBlocks.ChiseledStoneBricks, GameBlocks.InfestedChiseledStoneBricks }
    };

    private InfestedMasonry()
    {
    }

    internal static InfestedMasonry Rule { get; } = new();

    internal override BlockState Change(Level level, BlockPos pos, BlockState state) =>
        _infested.TryGetValue(state.GetBlock(), out Block infested) &&
        MakeRandom(pos.Above(SeedLift), Salt).NextFloat() <= Chance
            ? infested.DefaultBlockState
            : state;
}
