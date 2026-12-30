using System.Collections.Generic;
using ArcTwilightForest.Building;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Plants;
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

public sealed class LyingHollowLogBlock : HollowLogBlock
{
    private static readonly AABB[] s_solidZ = MakeWalls(1, 1);
    private static readonly AABB[] s_solidX = Turn(s_solidZ);
    private static readonly AABB[] s_emptyZ = MakeWalls(2, 2);
    private static readonly AABB[] s_emptyX = Turn(s_emptyZ);
    private static readonly AABB[] s_linedZ = MakeWalls(2, 3);
    private static readonly AABB[] s_linedX = Turn(s_linedZ);

    internal LyingHollowLogBlock(MaterialColor color, Item item) : base(color, item)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(HorizontalAxisProperty, DirectionAxis.X)
            .SetValue(Lining, LogLining.Empty));
    }

    internal static EnumProperty<DirectionAxis> HorizontalAxisProperty { get; } =
        new("axis", typeof(DirectionAxis), new HashSet<DirectionAxis> { DirectionAxis.X, DirectionAxis.Z });

    internal static EnumProperty<LogLining> Lining { get; } = new("variant", typeof(LogLining), LogLining.All);

    internal BlockState Along(DirectionAxis axis) => DefaultBlockState.SetValue(HorizontalAxisProperty, axis);

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData, StringId.TooltipsUse) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return Choose(state, player.GetMainHandItem().GetItem()) != null;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        float across = state.GetValue(HorizontalAxisProperty) == DirectionAxis.X ? hitZ : hitX;
        ItemInstance held = player.GetItemInHand(hand);
        LogLining next = IsInner(across, hitY) ? Choose(state, held.GetItem()) : null;
        if (next == null)
            return false;
        if (level.IsClientSide)
            return true;
        BlockState changed = state.SetValue(Lining, next);
        LogLining current = state.GetValue(Lining);
        if (next != LogLining.Empty)
            Fill(level, pos, changed, player, held, next == LogLining.Snow ? SoundType.Snow : SoundType.Grass);
        else if (current == LogLining.Snow)
            Shovel(level, pos, changed, player, held);
        else
            Trim(level, pos, changed, player, held, current == LogLining.MossAndGrass);
        return true;
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        if (rotation != Rotation.Clockwise90 && rotation != Rotation.Counterclockwise90)
            return state;
        return state.SetValue(HorizontalAxisProperty,
            state.GetValue(HorizontalAxisProperty) == DirectionAxis.X ? DirectionAxis.Z : DirectionAxis.X);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { HorizontalAxisProperty, Lining }, 2);
    }

    protected override AABB[] GetBoxes(BlockState state)
    {
        bool isAlongX = state.GetValue(HorizontalAxisProperty) == DirectionAxis.X;
        if (state.GetValue(Lining) == LogLining.Empty)
            return isAlongX ? s_emptyX : s_emptyZ;
        return isAlongX ? s_linedX : s_linedZ;
    }

    protected override AABB[] GetSolidBoxes(BlockState state)
    {
        return state.GetValue(HorizontalAxisProperty) == DirectionAxis.X ? s_solidX : s_solidZ;
    }

    private static LogLining Choose(BlockState state, Item held)
    {
        LogLining current = state.GetValue(Lining);
        if (current == LogLining.Empty)
        {
            if (held == Item.ByBlock(TwilightPlants.MossPatch))
                return LogLining.Moss;
            return held == ConsolesForever.Items.Items.Snowball ? LogLining.Snow : null;
        }

        if (current == LogLining.Snow)
            return held is ShovelItem ? LogLining.Empty : null;
        if (held is ShearsItem)
            return LogLining.Empty;
        return current == LogLining.Moss && held == Item.ByBlock(GameBlocks.Grass) ? LogLining.MossAndGrass : null;
    }

    private static void Shovel(Level level, BlockPos pos, BlockState cleared, Player player, ItemInstance shovel)
    {
        level.SetBlockAndUpdate(pos, cleared);
        PlaySound(level, pos, SoundType.Snow, SoundType.Snow.BreakSound);
        if (player.Abilities.Instabuild)
            return;
        shovel.HurtAndBreak(1, player);
        PopResource(level, pos, new ItemInstance(ConsolesForever.Items.Items.Snowball));
    }

    private static void Trim(Level level, BlockPos pos, BlockState cleared, Player player, ItemInstance shears,
        bool hasGrass)
    {
        Shear(level, pos, cleared, player, shears, TwilightPlants.MossPatch);
        if (hasGrass && !player.Abilities.Instabuild)
            PopResource(level, pos, new ItemInstance(GameBlocks.Grass));
    }

    private static AABB[] MakeWalls(double wall, double floor)
    {
        return new[]
        {
            PixelBox.Make(0, 0, 0, 16, floor, 16), PixelBox.Make(0, 16 - wall, 0, 16, 16, 16),
            PixelBox.Make(0, floor, 0, wall, 16 - wall, 16), PixelBox.Make(16 - wall, floor, 0, 16, 16 - wall, 16)
        };
    }

    private static AABB[] Turn(AABB[] walls)
    {
        var turned = new AABB[walls.Length];
        for (int i = 0; i < turned.Length; ++i)
            turned[i] = PixelBox.Turn(walls[i], Direction.East);
        return turned;
    }
}
