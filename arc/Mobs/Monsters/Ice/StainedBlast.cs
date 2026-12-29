using System;
using ArcTwilightForest.Building;
using ArcTwilightForest.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Mobs.Monsters.Ice;

internal static class StainedBlast
{
    private const int Range = 4;
    private const float Fuzz = 2.0f;
    private const float Strongest = 8.0f;
    private const int ColourSteps = 256;

    private static Block[] s_glass;
    private static Block[] s_clay;

    internal static void Register()
    {
        s_glass = Find("_stained_glass");
        s_clay = Find("_terracotta");
    }

    internal static void Stain(Level level, BlockPos center, Random random)
    {
        for (int x = -Range; x <= Range; ++x)
        for (int y = -Range; y <= Range; ++y)
        for (int z = -Range; z <= Range; ++z)
        {
            double distance = Math.Sqrt(x * x + y * y + z * z);
            if (distance < Range + (random.NextFloat() - random.NextFloat()) * Fuzz)
                StainBlock(level, center.Offset(x, y, z));
        }
    }

    private static void StainBlock(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        Block block = state.GetBlock();
        if (state.GetMaterial() == Material.Air || block.GetExplosionResistance(null) >= Strongest ||
            state.GetDestroySpeed(level, pos) < 0.0f)
            return;
        int colour = (int)block.GetMapColor(state, level, pos).Col;
        if (IsClear(state, block))
            level.SetBlockAndUpdate(pos, s_glass[FindClosest(colour)].DefaultBlockState);
        else if (state.IsSolidBlockingCube())
            level.SetBlockAndUpdate(pos, s_clay[FindClosest(colour)].DefaultBlockState);
    }

    private static bool IsClear(BlockState state, Block block) => state.IsCubeShaped() &&
        (!state.GetMaterial().IsSolid() || state.GetMaterial() == Material.Leaves || block == GameBlocks.Ice ||
         block == TwilightMasonry.AuroraBlock);

    private static int FindClosest(int colour)
    {
        int best = 0;
        int smallest = int.MaxValue;
        for (int i = 0; i < DyeColor.Colors.Count; ++i)
        {
            int dye = DyeColor.Colors[i].TextureDiffuseColor;
            int difference = Compare(colour, dye, ColourSteps * ColourSteps) + Compare(colour, dye, ColourSteps) +
                             Compare(colour, dye, 1);
            if (difference >= smallest)
                continue;
            best = i;
            smallest = difference;
        }

        return best;
    }

    private static int Compare(int first, int second, int channel) =>
        Math.Abs(first / channel % ColourSteps - second / channel % ColourSteps);

    private static Block[] Find(string suffix)
    {
        var blocks = new Block[DyeColor.Colors.Count];
        for (int i = 0; i < blocks.Length; ++i)
        {
            string name = DyeColor.Colors[i].SerializedName;
            blocks[i] = Block.BlockRegistry.Get(new ResourceLocation("minecraft",
                (name == "silver" ? "light_gray" : name) + suffix));
        }

        return blocks;
    }
}
