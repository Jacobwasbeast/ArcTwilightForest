using System;
using ArcTwilightForest.Critters;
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

internal sealed class CanopyMushroomFeature : Feature
{
    private const int CapRadius = 3;
    private const int ClearRadius = 4;
    private const int BranchStart = 6;
    private const double BranchTurn = 0.3;
    private const double BranchTilt = 0.2;

    private readonly Block _cap;
    private readonly MushroomCap _shape;
    private readonly bool _isRed;
    private readonly BlockState _stem;

    internal CanopyMushroomFeature(Block cap, MushroomCap shape, bool isRed) : base(false)
    {
        _cap = cap;
        _shape = shape;
        _isRed = isRed;
        _stem = HugeMushroomBlock.WithFace(
            HugeMushroomBlock.WithFace(GameBlocks.MushroomStem.DefaultBlockState, Direction.UP, false), Direction.Down,
            false);
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        int height = 9 + random.NextInt(5) + (_isRed ? 3 : 0);
        if (!HasRoom(level, origin, height))
            return false;
        MushroomCaps.Place(level, origin, height, CapRadius, _cap.DefaultBlockState, _shape);
        int bugs = Math.Max(0, random.NextInt(10) - 4) / 2;
        for (int y = 0; y < height; ++y)
        {
            MushroomCaps.Set(level, origin.Above(y), _stem);
            if (bugs > 0 && y > height / 2 && random.NextInt(10) == 9 && AddFirefly(level, random, origin.Above(y)))
                --bugs;
        }

        int branches = _isRed ? 3 : Math.Max(random.NextInt(5), 3);
        float turn = random.NextFloat();
        for (int i = 0; i < branches; ++i)
        {
            double length = _isRed ? 10 + random.NextInt(2) : 9 - random.NextInt(2);
            PlaceBranch(level, random, origin.Above(height - BranchStart + i), length, BranchTurn * i + turn, ref bugs);
        }

        return true;
    }

    private void PlaceBranch(Level level, Random random, BlockPos start, double length, double turn, ref int bugs)
    {
        BlockPos end = TreeAngle.Translate(start, length, turn, BranchTilt);
        var line = new VoxelLine(start, new BlockPos(end.X, start.Y, end.Z));
        while (line.MoveNext())
            MushroomCaps.Set(level, line.Current, GameBlocks.MushroomStem.DefaultBlockState);
        for (int y = start.Y; y <= end.Y; ++y)
        {
            var pos = new BlockPos(end.X, y, end.Z);
            MushroomCaps.Set(level, pos,
                y == start.Y ? HugeMushroomBlock.WithFace(_stem, Direction.Down, true) : _stem);
            if (bugs > 0 && random.NextInt(20) == 0 && AddFirefly(level, random, pos))
                --bugs;
        }

        MushroomCaps.Place(level, end, 1, CapRadius - 1, _cap.DefaultBlockState, _shape);
    }

    private static bool AddFirefly(Level level, Random random, BlockPos pos)
    {
        Direction side = DirectionPlane.Horizontal.GetRandomDirection(random);
        if (!level.IsEmptyBlock(pos.Relative(side)))
            return false;
        ForestEdits.Set(level, pos.Relative(side),
            TwilightCritters.Firefly.DefaultBlockState.SetValue(DirectionalBlock.Facing, side));
        return true;
    }

    private static bool HasRoom(Level level, BlockPos origin, int height)
    {
        BlockState ground = level.GetBlockState(origin.Below());
        if (origin.Y < 1 || origin.Y + height + 1 >= Level.MaxBuildHeight ||
            !TreeSpace.IsSoil(ground) && ground.GetBlock() != GameBlocks.Mycelium)
            return false;
        for (int y = 0; y <= height; ++y)
        {
            int radius = y <= 3 ? 0 : ClearRadius;
            for (int x = -radius; x <= radius; ++x)
            {
                for (int z = -radius; z <= radius; ++z)
                {
                    Material material = level.GetBlockState(origin.Offset(x, y, z)).GetMaterial();
                    if (material != Material.Air && material != Material.Leaves)
                        return false;
                }
            }
        }

        return true;
    }
}
