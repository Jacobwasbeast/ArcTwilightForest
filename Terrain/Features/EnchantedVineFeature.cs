using System;
using ArcTwilightForest.Terrain.Decoration;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class EnchantedVineFeature : Feature
{
    private const int Width = 16;
    private const int Rarity = 7;
    private const int TreeRarity = 8;

    internal EnchantedVineFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        for (int i = 0; i < Width * Width; ++i)
        {
            int x = origin.X + i % Width;
            int z = origin.Z + i / Width;
            if (level.GetBiome(new BlockPos(x, 0, z)) is not TwilightBiome { Kind: ForestBiome.EnchantedForest })
                continue;
            int top = 0;
            foreach (Direction side in DirectionPlane.Horizontal.Iterator())
                top = Math.Max(top, level.GetHeightmapHeight(x + side.StepX, z + side.StepZ));
            for (int y = TerrainHeights.SeaLevel / 2; y <= top; ++y)
            {
                var pos = new BlockPos(x, y, z);
                if (random.NextInt(Rarity) == 0 && level.IsEmptyBlock(pos))
                    HangVine(level, random, pos);
            }
        }

        return true;
    }

    private static void HangVine(Level level, Random random, BlockPos pos)
    {
        BlockState vine = GameBlocks.Vine.DefaultBlockState;
        bool isHeld = false;
        bool isOnTree = true;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            BlockState beside = level.GetBlockState(pos.Relative(side));
            if (beside.GetBlock() == TwilightTrees.RainbowOakLeaves || !beside.GetMaterial().BlocksMotion() ||
                !GameBlocks.Vine.MayPlace(level, pos, side.GetOpposite()))
                continue;
            isHeld = true;
            isOnTree &= TreeSpace.IsLog(beside) || beside.GetMaterial() == Material.Leaves;
            vine = vine.SetValue(VineBlock.GetPropertyForFace(side), true);
        }

        if (isHeld && (!isOnTree || random.NextInt(TreeRarity) == 0))
            ForestEdits.Set(level, pos, vine);
    }
}
