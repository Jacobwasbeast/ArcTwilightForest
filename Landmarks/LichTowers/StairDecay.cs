using System.Collections.Generic;
using ArcTwilightForest.Banisters;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class StairDecay : BlockChange
{
    private static readonly HashSet<Block> s_steps = FindSteps("twilight_oak", "canopy");

    private readonly float _chance;

    internal StairDecay(float chance) => _chance = chance;

    internal override BlockState Change(Level level, BlockPos pos, BlockState state)
    {
        Block block = state.GetBlock();
        if (!s_steps.Contains(block))
            return state;
        var step = new BlockPos(pos.X, block is BanisterBlock ? pos.Y - 1 : pos.Y, pos.Z);
        return MakeRandom(step, 1).NextFloat() < _chance ? null : state;
    }

    private static HashSet<Block> FindSteps(params string[] woods)
    {
        var steps = new HashSet<Block>();
        foreach (string wood in woods)
        {
            steps.Add(TwilightRegistry.FindBlock(wood + "_slab"));
            steps.Add(TwilightRegistry.FindBlock(wood + "_banister"));
        }

        return steps;
    }
}
