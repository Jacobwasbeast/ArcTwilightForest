using System.Collections.Generic;
using ArcTwilightForest.Building;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Banisters;

public sealed class BanisterBlock : BoxedBlock
{
    private const int SideCount = 4;
    private const int ShapeCount = 3;
    private const int ExtendedIndex = 12;

    private static readonly AABB[] s_tallPosts = { Post(2.5, 0, 16), Post(10.5, 0, 16) };
    private static readonly AABB[] s_shortPosts = { Post(2.5, 0, 4), Post(10.5, 0, 4) };
    private static readonly AABB[] s_extension = { Post(2.5, -8, 0), Post(10.5, -8, 0) };
    private static readonly AABB s_tallRail = PixelBox.Make(0, 12, 0, 16, 16, 4);
    private static readonly AABB s_shortRail = PixelBox.Make(0, 4, 0, 16, 8, 4);
    private static readonly AABB[][] s_shapes = MakeShapes();

    internal BanisterBlock(MaterialColor color) : base(Material.Wood, color)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Shape, BanisterShape.Tall).SetValue(Extended, false)
            .SetValue(HorizontalDirectionalBlock.Facing, Direction.North));
    }

    private static EnumProperty<BanisterShape> Shape { get; } = new("shape", typeof(BanisterShape),
        BanisterShape.All);

    private static BooleanProperty Extended { get; } = (BooleanProperty)BooleanProperty.Create("extended");

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(HorizontalDirectionalBlock.Facing, placer.GetDirection())
            .SetValue(Shape, level.GetBlock(pos.Above()) is BanisterBlock
                ? BanisterShape.Connected
                : BanisterShape.Tall);
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData, StringId.TooltipsRotate) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.GetMainHandItem().GetItem() is AxeItem;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.GetItemInHand(hand).GetItem() is not AxeItem)
            return false;
        if (level.IsClientSide)
            return true;
        BlockState turned = state.Cycle(Shape);
        if (StandsOnBanister(level, pos))
            turned = turned.SetValue(Extended, false);
        else if (turned.GetValue(Shape) == BanisterShape.Tall)
            turned = turned.Cycle(Extended);
        level.SetBlockAndUpdate(pos, turned);
        level.PlaySound(null, pos, SoundEvents.WoodPlace, SoundSource.Blocks, 1.0f, 1.0f, 16.0f);
        return true;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && state.GetValue(Extended) && StandsOnBanister(level, pos))
            level.SetBlockAndUpdate(pos, state.SetValue(Extended, false));
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(HorizontalDirectionalBlock.Facing,
            rotation.Rotate(state.GetValue(HorizontalDirectionalBlock.Facing)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(state.GetValue(HorizontalDirectionalBlock.Facing)));
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this,
            new Property[] { Shape, Extended, HorizontalDirectionalBlock.Facing }, 3);
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        HoverLines.AddGray(lines, "block.twilightforest.banister.cycle");
    }

    protected override AABB[] GetBoxes(BlockState state)
    {
        return s_shapes[(state.GetValue(Extended) ? ExtendedIndex : 0) + state.GetValue(Shape).Index * SideCount
                        + state.GetValue(HorizontalDirectionalBlock.Facing).Data2D];
    }

    private static bool StandsOnBanister(Level level, BlockPos pos)
    {
        BlockState below = level.GetBlockState(pos.Below());
        return below.GetBlock() is BanisterBlock && below.GetValue(Shape) != BanisterShape.Short;
    }

    private static AABB Post(double x, double bottom, double top) => PixelBox.Make(x, bottom, 0, x + 3, top, 3);

    private static AABB[][] MakeShapes()
    {
        var shapes = new AABB[ExtendedIndex * 2][];
        for (int shape = 0; shape < ShapeCount; ++shape)
        {
            var boxes = new List<AABB>(shape == BanisterShape.Short.Index ? s_shortPosts : s_tallPosts);
            if (shape == BanisterShape.Short.Index)
                boxes.Add(s_shortRail);
            else if (shape == BanisterShape.Tall.Index)
                boxes.Add(s_tallRail);
            FillSides(shapes, shape * SideCount, boxes);
            boxes.AddRange(s_extension);
            FillSides(shapes, ExtendedIndex + shape * SideCount, boxes);
        }

        return shapes;
    }

    private static void FillSides(AABB[][] shapes, int start, List<AABB> boxes)
    {
        for (int side = 0; side < SideCount; ++side)
        {
            var turned = new AABB[boxes.Count];
            for (int i = 0; i < turned.Length; ++i)
                turned[i] = PixelBox.Turn(boxes[i], Direction.From2DDataValue(side));
            shapes[start + side] = turned;
        }
    }
}
