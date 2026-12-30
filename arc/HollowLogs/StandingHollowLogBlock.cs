using ArcTwilightForest.Building;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.HollowLogs;

public sealed class StandingHollowLogBlock : HollowLogBlock
{
    internal StandingHollowLogBlock(MaterialColor color) : base(color, null) => DerivedInit();

    internal static AABB[] Outline { get; } = MakeWalls(2);
    internal static AABB[] Solid { get; } = MakeWalls(1);

    internal LyingHollowLogBlock Lying { get; set; }
    internal ClimbableHollowLogBlock Laddered { get; set; }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return direction.Axis == DirectionAxis.Y ? DefaultBlockState : Lying.Along(direction.Axis);
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData, StringId.TooltipsPlace) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return Choose(player.GetMainHandItem().GetItem()) != null;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        LogClimb climb = IsInner(hitX, hitZ) ? Choose(held.GetItem()) : null;
        if (climb == null)
            return false;
        if (level.IsClientSide)
            return true;
        Direction facing = direction.Axis == DirectionAxis.Y ? player.GetDirection().GetOpposite() : direction;
        Fill(level, pos, Laddered.With(climb, facing), player, held,
            climb == LogClimb.Vine ? GameBlocks.Vine.SoundType : SoundType.Ladder);
        return true;
    }

    protected override AABB[] GetBoxes(BlockState state) => Outline;

    protected override AABB[] GetSolidBoxes(BlockState state) => Solid;

    private static LogClimb Choose(Item held)
    {
        if (held == Item.ByBlock(GameBlocks.Vine))
            return LogClimb.Vine;
        return held == Item.ByBlock(GameBlocks.Ladder) ? LogClimb.Ladder : null;
    }

    private static AABB[] MakeWalls(double wall)
    {
        return new[]
        {
            PixelBox.Make(0, 0, 0, 16, 16, wall), PixelBox.Make(0, 0, 16 - wall, 16, 16, 16),
            PixelBox.Make(0, 0, wall, wall, 16, 16 - wall), PixelBox.Make(16 - wall, 0, wall, 16, 16, 16 - wall)
        };
    }
}
