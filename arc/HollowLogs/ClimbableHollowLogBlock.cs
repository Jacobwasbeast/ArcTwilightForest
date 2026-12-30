using ArcTwilightForest.Building;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.HollowLogs;

public sealed class ClimbableHollowLogBlock : HollowLogBlock
{
    private const int SideCount = 4;
    private static readonly AABB s_ladder = PixelBox.Make(0, 0, 13, 16, 16, 16);
    private static readonly AABB[][] s_outlines = AddLadders(StandingHollowLogBlock.Outline);
    private static readonly AABB[][] s_solids = AddLadders(StandingHollowLogBlock.Solid);

    private readonly StandingHollowLogBlock _bare;

    internal ClimbableHollowLogBlock(MaterialColor color, Item item, StandingHollowLogBlock bare) : base(color, item)
    {
        _bare = bare;
        StoresAllStates = true;
        DerivedInit();
        SetClimbable();
        RegisterDefaultState(With(StateDefinition.Any(), LogClimb.Vine, Direction.North));
    }

    private static EnumProperty<LogClimb> Climb { get; } = new("variant", typeof(LogClimb), LogClimb.All);

    internal BlockState With(LogClimb climb, Direction facing) => With(DefaultBlockState, climb, facing);

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData, StringId.TooltipsShear) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.GetMainHandItem().GetItem() is ShearsItem;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() is not ShearsItem || !IsInner(hitX, hitZ))
            return false;
        if (!level.IsClientSide)
            Shear(level, pos, _bare.DefaultBlockState, player, held,
                state.GetValue(Climb) == LogClimb.Vine ? GameBlocks.Vine : GameBlocks.Ladder);
        return true;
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
        return new BlockStateDefinition(this, new Property[] { Climb, HorizontalDirectionalBlock.Facing }, 2);
    }

    protected override AABB[] GetBoxes(BlockState state)
    {
        return Pick(state, StandingHollowLogBlock.Outline, s_outlines);
    }

    protected override AABB[] GetSolidBoxes(BlockState state) => Pick(state, StandingHollowLogBlock.Solid, s_solids);

    private static BlockState With(BlockState state, LogClimb climb, Direction facing)
    {
        return state.SetValue(Climb, climb).SetValue(HorizontalDirectionalBlock.Facing, facing);
    }

    private static AABB[] Pick(BlockState state, AABB[] bare, AABB[][] laddered)
    {
        return state.GetValue(Climb) == LogClimb.Vine
            ? bare
            : laddered[state.GetValue(HorizontalDirectionalBlock.Facing).Data2D];
    }

    private static AABB[][] AddLadders(AABB[] walls)
    {
        var shapes = new AABB[SideCount][];
        for (int side = 0; side < SideCount; ++side)
        {
            var boxes = new AABB[walls.Length + 1];
            walls.CopyTo(boxes, 0);
            boxes[walls.Length] = PixelBox.Turn(s_ladder, Direction.From2DDataValue(side));
            shapes[side] = boxes;
        }

        return shapes;
    }
}
