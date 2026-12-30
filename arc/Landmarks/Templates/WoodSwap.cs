using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class WoodSwap : BlockChange
{
    private static readonly string[] s_parts =
    {
        "banister", "button", "fence", "fence_gate", "planks", "pressure_plate", "slab", "stairs"
    };

    private readonly Dictionary<Block, Block> _swaps = new();

    internal WoodSwap(string wood, string other)
    {
        foreach (string part in s_parts)
        {
            Block first = TwilightRegistry.FindBlock(wood + "_" + part);
            Block second = TwilightRegistry.FindBlock(other + "_" + part);
            Add(first, second);
            if (first is SlabBlock slab && second is SlabBlock otherSlab)
                Add(slab.Double, otherSlab.Double);
        }
    }

    internal override BlockState Change(Level level, BlockPos pos, BlockState state) =>
        _swaps.TryGetValue(state.GetBlock(), out Block swap) ? BlockShapes.Copy(state, swap) : state;

    private void Add(Block first, Block second)
    {
        _swaps.Add(first, second);
        _swaps.Add(second, first);
    }
}
