using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Clouds;

public sealed class WispyCloudBlock : CloudBlock
{
    private static readonly AABB s_floor = PixelBox.Make(0, 0, 0, 16, 14, 16);

    internal WispyCloudBlock() : base(Material.Wool, MaterialColor.Snow, CloudWeather.Dry) => SetLightBlock(0);

    public override bool IsSolidRender(BlockState state) => false;

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => s_floor;

    public override bool MayReplaceWithPlace(LevelSource levelSource, BlockPos pos) => true;

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos,
        Direction direction)
    {
        return levelSource.GetBlock(pos.Relative(direction)) != this
               && base.ShouldRenderFace(state, levelSource, pos, direction);
    }
}
