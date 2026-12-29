using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Mushrooms;

internal sealed class GiantMushgloomFeature : Feature
{
    private const int ShortestStem = 2;
    private const int CapRadius = 1;
    private const int ThickCap = 2;

    internal GiantMushgloomFeature(bool notifies) : base(notifies)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        int height = ShortestStem + random.NextInt(2);
        if (!HasRoom(level, origin, height))
            return false;
        int layers = random.NextBoolean() ? 1 : ThickCap;
        for (int y = 0; y < layers; ++y)
            PlaceCap(level, origin.Above(height + y), y == layers - 1);
        BlockState stem = Turn(TwilightMushrooms.HugeStem, Direction.UP, Direction.Down);
        for (int y = 0; y < height; ++y)
            PlaceUnlessSolid(level, origin.Above(y), stem);
        return true;
    }

    private static bool HasRoom(Level level, BlockPos origin, int height)
    {
        if (origin.Y < 1 || origin.Y + height + 1 >= Level.MaxBuildHeight)
            return false;
        BlockState ground = level.GetBlockState(origin.Below());
        if (!TreeSpace.IsSoil(ground) && ground.GetBlock() != GameBlocks.Mycelium)
            return false;
        for (int y = 0; y <= height; ++y)
        {
            int radius = y <= ShortestStem ? 0 : CapRadius;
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

    private void PlaceCap(Level level, BlockPos center, bool isTop)
    {
        for (int x = -CapRadius; x <= CapRadius; ++x)
        {
            for (int z = -CapRadius; z <= CapRadius; ++z)
            {
                BlockState cap = Turn(TwilightMushrooms.HugeCap, Direction.Down);
                cap = HugeMushroomBlock.WithFace(cap, Direction.UP, isTop);
                cap = HugeMushroomBlock.WithFace(cap, Direction.West, x == -CapRadius);
                cap = HugeMushroomBlock.WithFace(cap, Direction.East, x == CapRadius);
                cap = HugeMushroomBlock.WithFace(cap, Direction.North, z == -CapRadius);
                cap = HugeMushroomBlock.WithFace(cap, Direction.South, z == CapRadius);
                PlaceUnlessSolid(level, center.Offset(x, 0, z), cap);
            }
        }
    }

    private void PlaceUnlessSolid(Level level, BlockPos pos, BlockState state)
    {
        if (!level.GetBlockState(pos).IsSolidRender())
            SetBlock(level, pos, state, DoBlockNotify ? Block.UpdateAll : Block.UpdateClients);
    }

    private static BlockState Turn(Block block, params Direction[] inward)
    {
        BlockState state = block.DefaultBlockState;
        foreach (Direction direction in inward)
            state = HugeMushroomBlock.WithFace(state, direction, false);
        return state;
    }
}
