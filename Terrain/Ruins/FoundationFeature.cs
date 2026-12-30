using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Ruins;

internal sealed class FoundationFeature : Feature
{
    private const int Narrowest = 5;
    private const int Widths = 5;
    private const int WallHeights = 5;
    private const int ClearHeight = 4;
    private const int CellarHeight = 3;
    private const int CellarDepth = 3;
    private const int FloorOdds = 3;
    private const int WallLooks = 10;
    private const int FloorLooks = 56;

    internal FoundationFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        int width = Narrowest + random.NextInt(Widths);
        int length = Narrowest + random.NextInt(Widths);
        if (!ForestSurface.IsClear(level, origin.Offset(1, 0, 1), width - 1, ClearHeight, length - 1, false))
            return false;
        for (int x = 0; x <= width; ++x)
        {
            for (int z = 0; z <= length; ++z)
            {
                BlockPos pos = origin.Offset(x, -1, z);
                if (x == 0 || z == 0 || x == width || z == length)
                    BuildWall(level, random, pos, PickSide(random, x, z, width, length));
                else if (random.NextInt(FloorOdds) != 0)
                    ForestEdits.Set(level, pos, PickFloor(random));
            }
        }

        if (random.NextBoolean())
            DigCellar(level, random, origin.Offset(1, -CellarDepth, 1), width - 2, length - 2);
        return true;
    }

    private static Direction PickSide(Random random, int x, int z, int width, int length)
    {
        Direction alongX = x == 0 ? Direction.West : x == width ? Direction.East : null;
        Direction alongZ = z == 0 ? Direction.North : z == length ? Direction.South : null;
        if (alongX == null || alongZ == null)
            return alongX ?? alongZ;
        return random.NextBoolean() ? alongX : alongZ;
    }

    private static void BuildWall(Level level, Random random, BlockPos foot, Direction side)
    {
        int height = 1 + random.NextInt(WallHeights);
        for (int y = 0; y < height; ++y)
        {
            Block block = random.NextInt(y + 1) > 0 ? GameBlocks.Cobblestone : GameBlocks.MossyCobblestone;
            ForestEdits.Set(level, foot.Above(y), block.DefaultBlockState);
        }

        ForestEdits.Set(level, foot.Above(height), PickTop(random, random.NextInt(height + 1) == 0, side));
    }

    private static BlockState PickTop(Random random, bool isMossy, Direction side)
    {
        int look = random.NextInt(WallLooks);
        if (look < 5)
            return (isMossy ? GameBlocks.MossyCobblestone : GameBlocks.Cobblestone).DefaultBlockState;
        if (look == 5)
            return (isMossy ? GameBlocks.MossyCobblestoneSlab : GameBlocks.CobblestoneSlab).DefaultBlockState;
        Block stairs = isMossy ? GameBlocks.MossyCobblestoneStairs : GameBlocks.StoneStairs;
        Direction facing = look < 8 ? side.GetClockWise() : side.GetCounterClockWise();
        return stairs.DefaultBlockState.SetValue(StairBlock.Facing, facing);
    }

    private static BlockState PickFloor(Random random)
    {
        int look = random.NextInt(FloorLooks);
        if (look < 39)
            return GameBlocks.OakPlanks.DefaultBlockState;
        if (look == 39)
            return GameBlocks.OakSlab.DefaultBlockState;
        Direction facing = look < 46 ? Direction.North :
            look < 52 ? Direction.South :
            look < 54 ? Direction.East : Direction.West;
        return GameBlocks.OakStairs.DefaultBlockState.SetValue(StairBlock.Facing, facing);
    }

    private static void DigCellar(Level level, Random random, BlockPos ceiling, int width, int length)
    {
        int chestX = PickInside(random, width);
        int chestZ = PickInside(random, length);
        for (int x = 0; x <= width; ++x)
        {
            for (int z = 0; z <= length; ++z)
            {
                bool isAtSideX = x == 0 || x == width;
                bool isAtSideZ = z == 0 || z == length;
                BlockState filling = (isAtSideX && isAtSideZ ? GameBlocks.OakFence : GameBlocks.Air).DefaultBlockState;
                for (int y = 1 - CellarHeight; y <= 0; ++y)
                    ForestEdits.Set(level, ceiling.Offset(x, y, z), filling);
                if (x == chestX && z == chestZ ||
                    !isAtSideX && !isAtSideZ && random.NextInt(FloorOdds) != 0)
                    ForestEdits.Set(level, ceiling.Offset(x, -CellarHeight, z), PickFloor(random));
            }
        }

        BlockPos chest = ceiling.Offset(chestX, 1 - CellarHeight, chestZ);
        var canvas = new PieceCanvas(level, new BoundingBox(chest.X, chest.Y, chest.Z, chest.X, chest.Y, chest.Z),
            random);
        if (level.HasChunkAt(chest))
            canvas.PlaceChest("foundation_basement", Direction.North, chest);
    }

    private static int PickInside(Random random, int width) => random.NextInt(width) + 1;
}
