using System.Collections.Generic;
using ArcTwilightForest.Building;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Ironwork;

public sealed class WroughtIronFenceBlock : BoxedBlock
{
    private const int NorthBit = 1;
    private const int EastBit = 2;
    private const int SouthBit = 4;
    private const int WestBit = 8;
    private const int PostIndex = 16;
    private const int CappedIndex = 32;
    private const int ShapeCount = 48;
    private const int CappedData = 1;
    private const int PostData = 2;

    private static readonly EnumProperty<FenceSide> s_north = MakeSide("north_fence");
    private static readonly EnumProperty<FenceSide> s_east = MakeSide("east_fence");
    private static readonly EnumProperty<FenceSide> s_south = MakeSide("south_fence");
    private static readonly EnumProperty<FenceSide> s_west = MakeSide("west_fence");
    private static readonly AABB s_northBox = PixelBox.Make(7, 0, 0, 9, 16, 8);
    private static readonly AABB s_southBox = PixelBox.Make(7, 0, 8, 9, 16, 16);
    private static readonly AABB s_eastBox = PixelBox.Make(8, 0, 7, 16, 16, 9);
    private static readonly AABB s_westBox = PixelBox.Make(0, 0, 7, 8, 16, 9);
    private static readonly AABB s_postBox = PixelBox.Make(7, 0, 7, 9, 16, 9);
    private static readonly AABB s_neckBox = PixelBox.Make(7.5, 16, 7.5, 8.5, 17, 8.5);
    private static readonly AABB s_headBox = PixelBox.Make(6.5, 17, 6.5, 9.5, 20, 9.5);
    private static readonly AABB[][] s_shapes = MakeShapes();

    internal WroughtIronFenceBlock() : base(Material.Metal, MaterialColor.Metal)
    {
        BlockType = BlockType.Fence;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Post, FencePost.None).SetValue(s_north, FenceSide.None)
            .SetValue(s_east, FenceSide.None).SetValue(s_south, FenceSide.None).SetValue(s_west, FenceSide.None));
    }

    private static EnumProperty<FencePost> Post { get; } = new("post", typeof(FencePost), FencePost.All);

    internal static bool IsCapped(BlockState state) => state.GetValue(Post) == FencePost.Capped;

    internal static bool IsPost(BlockState state) => state.GetValue(Post) == FencePost.Post;

    internal BlockState SetCapped(BlockState state, bool capped)
    {
        return state.SetValue(Post, capped ? FencePost.Capped : FencePost.None);
    }

    internal bool HasPost(LevelSource levelSource, BlockPos pos)
    {
        BlockState state = levelSource.GetBlockState(pos);
        return state.GetBlock() == this
               && FillVirtualBlockStateProperties(state, levelSource, pos).GetValue(Post) != FencePost.None;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && (IsPost(state) || IsCapped(state) && !IsOpenAbove(level, pos)))
            level.SetBlockAndUpdate(pos, SetCapped(state, false));
    }

    public override BlockState FillVirtualBlockStateProperties(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return state.SetValue(s_north, SideAt(levelSource, pos, Direction.North))
            .SetValue(s_east, SideAt(levelSource, pos, Direction.East))
            .SetValue(s_south, SideAt(levelSource, pos, Direction.South))
            .SetValue(s_west, SideAt(levelSource, pos, Direction.West))
            .SetValue(Post, PostAt(state, levelSource, pos));
    }

    public override BlockState GetBlockState(int data) => data == PostData
        ? DefaultBlockState.SetValue(Post, FencePost.Post)
        : SetCapped(DefaultBlockState, data == CappedData);

    public override int ConvertBlockStateToLegacyData(BlockState state) =>
        IsPost(state) ? PostData : IsCapped(state) ? CappedData : 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Post, s_north, s_east, s_south, s_west }, 5);
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        HoverLines.AddGray(lines, "block.twilightforest.wrought_iron_fence.cap");
    }

    protected override AABB[] GetBoxes(BlockState state)
    {
        FencePost post = state.GetValue(Post);
        int index = post == FencePost.Capped ? CappedIndex : post == FencePost.Post ? PostIndex : 0;
        index |= state.GetValue(s_north) == FenceSide.None ? 0 : NorthBit;
        index |= state.GetValue(s_east) == FenceSide.None ? 0 : EastBit;
        index |= state.GetValue(s_south) == FenceSide.None ? 0 : SouthBit;
        index |= state.GetValue(s_west) == FenceSide.None ? 0 : WestBit;
        return s_shapes[index];
    }

    private FencePost PostAt(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        if (IsCapped(state) && IsOpenAbove(levelSource, pos))
            return FencePost.Capped;
        if (IsPost(state))
            return FencePost.Post;
        BlockPos other = pos;
        while (levelSource.GetBlock(other) == this)
        {
            if (IsJoint(levelSource, other) || IsCapped(levelSource.GetBlockState(other)))
                return FencePost.Post;
            other = other.Above();
        }

        for (other = pos.Below(); levelSource.GetBlock(other) == this; other = other.Below())
        {
            if (IsJoint(levelSource, other))
                return FencePost.Post;
        }

        return FencePost.None;
    }

    private bool IsJoint(LevelSource levelSource, BlockPos pos)
    {
        bool north = Joins(levelSource, pos, Direction.North);
        bool east = Joins(levelSource, pos, Direction.East);
        bool south = Joins(levelSource, pos, Direction.South);
        bool west = Joins(levelSource, pos, Direction.West);
        return north != south || east != west || north == east;
    }

    private FenceSide SideAt(LevelSource levelSource, BlockPos pos, Direction side)
    {
        if (!Joins(levelSource, pos, side))
            return FenceSide.None;
        return FenceSide.Of(ContinuesIn(levelSource, pos.Above(), side), ContinuesIn(levelSource, pos.Below(), side));
    }

    private bool ContinuesIn(LevelSource levelSource, BlockPos pos, Direction side)
    {
        return levelSource.GetBlock(pos) == this && Joins(levelSource, pos, side);
    }

    private static bool Joins(LevelSource levelSource, BlockPos pos, Direction side)
    {
        BlockPos next = pos.Relative(side);
        return levelSource.GetBlock(next) is WroughtIronFenceBlock or WallBlock or ThinFenceBlock
               || SturdySides.Has(levelSource, next, side.GetOpposite());
    }

    private static bool IsOpenAbove(LevelSource levelSource, BlockPos pos)
    {
        return levelSource.GetBlock(pos.Above()).MayReplaceWithPlace(levelSource, pos.Above());
    }

    private static EnumProperty<FenceSide> MakeSide(string name) => new(name, typeof(FenceSide), FenceSide.All);

    private static AABB[][] MakeShapes()
    {
        var shapes = new AABB[ShapeCount][];
        for (int i = 0; i < ShapeCount; ++i)
        {
            var boxes = new List<AABB>();
            if ((i & NorthBit) != 0)
                boxes.Add(s_northBox);
            if ((i & EastBit) != 0)
                boxes.Add(s_eastBox);
            if ((i & SouthBit) != 0)
                boxes.Add(s_southBox);
            if ((i & WestBit) != 0)
                boxes.Add(s_westBox);
            if (i >= PostIndex)
                boxes.Add(s_postBox);
            if (i >= CappedIndex)
            {
                boxes.Add(s_neckBox);
                boxes.Add(s_headBox);
            }

            shapes[i] = boxes.Count == 0 ? new[] { PixelBox.Make(0, 0, 0, 16, 16, 16) } : boxes.ToArray();
        }

        return shapes;
    }
}
