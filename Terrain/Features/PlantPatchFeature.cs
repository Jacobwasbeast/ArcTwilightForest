using System;
using ArcTwilightForest.Terrain.Decoration;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal class PlantPatchFeature : Feature
{
    private readonly Func<Random, BlockPos, BlockState> _pick;

    internal PlantPatchFeature(BlockState plant) : this((random, pos) => plant)
    {
    }

    internal PlantPatchFeature(Func<Random, BlockPos, BlockState> pick) : base(false) => _pick = pick;

    internal int Tries { get; init; } = 96;
    internal int Spread { get; init; } = 7;
    internal int Rise { get; init; } = 3;
    internal bool NeedsSoil { get; init; }
    internal bool NeedsWater { get; init; }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        bool isPlaced = false;
        for (int i = 0; i < Tries; ++i)
        {
            BlockPos pos = origin.Offset(random.NextInt(Spread + 1) - random.NextInt(Spread + 1),
                random.NextInt(Rise + 1) - random.NextInt(Rise + 1),
                random.NextInt(Spread + 1) - random.NextInt(Spread + 1));
            BlockState plant = _pick(random, pos);
            if (!level.IsEmptyBlock(pos) || NeedsWater && !HasWaterBeside(level, pos.Below()) ||
                NeedsSoil && !TreeSpace.IsSoil(level.GetBlockState(pos.Below())) ||
                !plant.GetBlock().MayPlace(level, pos))
                continue;
            if (plant.GetBlock() is DoublePlantBlock tall)
                tall.PlaceAt(level, pos, Block.UpdateClients);
            else
                ForestEdits.Set(level, pos, plant);
            isPlaced = true;
        }

        return isPlaced;
    }

    private static bool HasWaterBeside(Level level, BlockPos pos)
    {
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            if (level.GetBlockState(pos.Relative(side)).GetMaterial() == Material.Water)
                return true;
        }

        return false;
    }
}
