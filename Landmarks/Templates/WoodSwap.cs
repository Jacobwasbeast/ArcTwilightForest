using System;
using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class WoodSwap : BlockChange
{
    private const string Banister = "banister";
    private const string Slab = "slab";
    private const string TypeTag = "type";

    private static readonly string[] s_parts =
    {
        Banister, "button", "fence", "fence_gate", "planks", "pressure_plate", "stairs"
    };
    private static readonly string[] s_gameWoods = { "oak", "spruce", "birch", "jungle", "acacia", "dark_oak" };

    private readonly Dictionary<Block, Block> _swaps = new();

    internal WoodSwap(string wood, string other)
    {
        foreach (string part in s_parts)
        {
            _swaps.Add(NamedBlocks.Get(GetName(wood, part)).GetBlock(),
                NamedBlocks.Get(GetName(other, part)).GetBlock());
        }

        _swaps.Add(FindSlab(wood, "bottom"), FindSlab(other, "bottom"));
        _swaps.Add(FindSlab(wood, "double"), FindSlab(other, "double"));
    }

    internal static WoodSwap MakeBoth(string wood, string other)
    {
        var swap = new WoodSwap(wood, other);
        foreach (KeyValuePair<Block, Block> back in new WoodSwap(other, wood)._swaps)
            swap._swaps.Add(back.Key, back.Value);
        return swap;
    }

    internal override BlockState Change(Level level, BlockPos pos, BlockState state) =>
        _swaps.TryGetValue(state.GetBlock(), out Block swap) ? BlockShapes.Copy(state, swap) : state;

    private static Block FindSlab(string wood, string type)
    {
        var shape = new CompoundTag();
        shape.PutString(TypeTag, type);
        return NamedBlocks.Get(GetName(wood, Slab), shape).GetBlock();
    }

    private static string GetName(string wood, string part)
    {
        bool isGameBlock = part != Banister && Array.IndexOf(s_gameWoods, wood) >= 0;
        return (isGameBlock ? "minecraft:" : "twilightforest:") + wood + "_" + part;
    }
}
