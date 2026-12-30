using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Courtyards;

internal sealed class TerraceEdge : BlockChange
{
    private readonly HashSet<BlockState> _joints = new()
    {
        GameBlocks.StoneBricks.DefaultBlockState, GameBlocks.MossyStoneBricks.DefaultBlockState,
        GameBlocks.CrackedStoneBricks.DefaultBlockState, GameBlocks.StoneBrickSlab.DefaultBlockState,
        GameBlocks.MossyStoneBrickSlab.DefaultBlockState
    };

    private TerraceEdge()
    {
    }

    internal static TerraceEdge Rule { get; } = new();

    internal override BlockState Change(Level level, BlockPos pos, BlockState state)
    {
        Block block = state.GetBlock();
        bool isDouble = block == GameBlocks.DoubleSandstoneSlab;
        if (!isDouble && block != GameBlocks.SandstoneSlab)
            return state;
        BlockState there = level.GetBlockState(pos);
        if (isDouble && _joints.Contains(there))
            return GameBlocks.StoneBrickSlab.DefaultBlockState;
        if (there.GetMaterial() == Material.Air)
            return null;
        return (isDouble ? GameBlocks.StoneBricks : GameBlocks.StoneBrickSlab).DefaultBlockState;
    }
}
