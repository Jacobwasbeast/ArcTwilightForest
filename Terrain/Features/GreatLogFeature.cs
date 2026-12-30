using ArcTwilightForest.Critters;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Terrain.Decoration;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class GreatLogFeature : Feature
{
    private const int Width = 4;
    private const int Height = 3;
    private const int Length = 9;
    private const int Start = 3;
    private const int Middle = 4;

    internal GreatLogFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        bool isAlongX = random.NextBoolean();
        if (!ForestSurface.IsClear(level, origin, isAlongX ? Length : Width, Height, isAlongX ? Width : Length, false))
            return false;
        Direction along = isAlongX ? Direction.East : Direction.South;
        Direction across = isAlongX ? Direction.South : Direction.East;
        BlockState log = TwilightWoods.TwilightOak.Log.DefaultBlockState
            .SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, along.Axis);
        PlaceWalls(level, random, origin, along, across, log);
        for (int i = Start; i < Start + Middle; ++i)
        {
            for (int side = 1; side <= 2; ++side)
            {
                BlockPos floor = origin.Relative(along, i).Relative(across, side);
                bool isLog = random.NextBoolean();
                ForestEdits.Set(level, floor.Below(), isLog ? log : GameBlocks.GrassBlock.DefaultBlockState);
                if (!isLog || random.NextBoolean())
                    ForestEdits.Set(level, floor, TwilightPlants.MossPatch.DefaultBlockState);
                if (random.NextBoolean())
                    ForestEdits.Set(level, floor.Above(3), TwilightPlants.MossPatch.DefaultBlockState);
            }
        }

        bool isFar = random.NextBoolean();
        PlaceLeaves(level, random, origin.Relative(along, random.NextInt(3) + 2), along, across, isFar);
        BlockPos bug = origin.Relative(along, random.NextInt(Middle) + Start).Relative(across, isFar ? 0 : 3);
        ForestEdits.Set(level, bug.Above(2), TwilightCritters.Firefly.DefaultBlockState);
        return true;
    }

    private static void PlaceWalls(Level level, Random random, BlockPos origin, Direction along, Direction across,
        BlockState log)
    {
        for (int part = 0; part < 6; ++part)
        {
            int y = part / 2;
            int side = y == 2 ? 1 + part % 2 : part % 2 * 3;
            int first = Start - random.NextInt(3);
            int last = Start + Middle + random.NextInt(3);
            for (int i = first; i < last; ++i)
                ForestEdits.Set(level, origin.Relative(along, i).Relative(across, side).Above(y), log);
        }
    }

    private static void PlaceLeaves(Level level, Random random, BlockPos start, Direction along, Direction across,
        bool isFar)
    {
        BlockState leaves = TwilightTrees.OakLeaves.DefaultBlockState.SetValue(LeafBlock.Decayable, false);
        for (int i = 0; i < 3; ++i)
        {
            if (random.NextBoolean())
                continue;
            BlockPos pos = start.Relative(along, i).Relative(across, isFar ? 3 : 0).Above(2);
            ForestEdits.Set(level, pos, leaves);
            if (random.NextBoolean())
                ForestEdits.Set(level, pos.Above(), leaves);
            if (random.NextBoolean())
                ForestEdits.Set(level, pos.Relative(across, isFar ? 1 : -1), leaves);
        }
    }
}
