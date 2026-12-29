using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Plants;

public class ForestPlantBlock : Bush
{
    private readonly AABB _shape;

    internal ForestPlantBlock(Material material, AABB shape) : base(material)
    {
        _shape = shape;
        SetTicking(false);
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => _shape;

    public override bool MayReplaceWithPlace(LevelSource levelSource, BlockPos pos) => Material.IsReplaceable();

    internal static bool HasSolidTop(Level level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetBlockFaceShape(level, pos, Direction.UP) == BlockFaceShape.Solid;
    }
}
