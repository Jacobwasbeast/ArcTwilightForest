using System;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Scepters;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Candles;

public sealed class CandelabraBlock : CandleHolderBlock
{
    internal const int Places = 3;
    private const int NormalLight = 5;
    private const int FaintLight = 2;
    private const int SignalPerCandle = 3;
    private const double SplitLow = 0.375;
    private const double SplitHigh = 0.625;

    internal CandelabraBlock() : base(Material.Decoration, MaterialColor.Stone)
    {
        DerivedInit();
        BlockState state = StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(OnWall, false)
            .SetValue(CandleLighting.Property, CandleLighting.None);
        foreach (AbstractProperty<bool> candle in Candles)
            state = state.SetValue(candle, false);
        RegisterDefaultState(state);
    }

    internal static DirectionProperty Facing => HorizontalDirectionalBlock.Facing;

    internal static AbstractProperty<bool> OnWall { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("on_wall");

    private static AbstractProperty<bool>[] Candles { get; } =
    {
        (AbstractProperty<bool>)BooleanProperty.Create("has_candle_1"),
        (AbstractProperty<bool>)BooleanProperty.Create("has_candle_2"),
        (AbstractProperty<bool>)BooleanProperty.Create("has_candle_3")
    };

    public override BlockEntity NewBlockEntity(Level level, int data) => TwilightCandles.CandelabraType.Instantiate();

    public override int GetLightEmission(BlockState state)
    {
        CandleLighting lighting = state.GetValue(CandleLighting.Property);
        if (lighting == CandleLighting.None)
            return 0;
        return (lighting == CandleLighting.Normal ? NormalLight : FaintLight) * CountCandles(state);
    }

    public override bool MayPlace(Level level, BlockPos pos) =>
        base.MayPlace(level, pos) && (HasFloor(level, pos) || FindWall(level, pos, Direction.North) != null);

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction look = placer?.GetDirection() ?? Direction.North;
        Direction wall = FindWall(level, pos, direction.Axis == DirectionAxis.Y ? look : direction.GetOpposite());
        bool isStanding = wall == null || direction == Direction.UP && HasFloor(level, pos);
        return DefaultBlockState.SetValue(OnWall, !isStanding).SetValue(Facing, isStanding ? look : wall);
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state) =>
        state.GetValue(OnWall) ? HasWall(level, pos, state.GetValue(Facing)) : HasFloor(level, pos);

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (!level.IsClientSide && level.GetBlockEntity(pos) is CandelabraEntity holder)
            ShowCandles(level, pos, state, holder);
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        UpdateSupport(level, pos, state);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        UpdateSupport(level, pos, state);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && !CanSurvive(level, pos, state))
            level.DestroyBlock(pos, true);
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.ForCandle(this, tooltipData) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        ItemInstance held = player.GetMainHandItem();
        return CandleColour.Of(held) != null || player.IsSneaking() || FindLighting(state, held) != null ||
               CandleFlames.CanTend(level, pos, state, player, held);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (CandleColour.Of(held) != null || player.IsSneaking())
            return Swap(level, pos, state, player, held, FindPlace(state, hitX, hitZ));
        if (FindLighting(state, held) is not { } lighting)
            return CandleFlames.Tend(level, pos, state, player, held);
        if (level.IsClientSide)
            return true;
        bool isDim = lighting == CandleLighting.Dim;
        CandleFlames.Change(level, pos, state, lighting);
        CandleFlames.Burst(level, pos, FindFlames(state), isDim ? CandleFlames.Dim : CandleFlames.Ominous);
        level.PlaySound(null, pos, isDim ? TwilightSounds.CandelabraDims : TwilightSounds.CandelabraSparks,
            SoundSource.Blocks, 1.0f, level.Random.NextFloat() * 0.1f + 0.9f, TwilightSounds.Range);
        if (isDim && !player.Abilities.Instabuild)
            held.Shrink(1);
        return true;
    }

    public override bool IsSignalSource(BlockState state) => true;

    public override int GetSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        if (state.GetValue(CandleLighting.Property) != CandleLighting.Dim)
            return 0;
        Direction away = state.GetValue(OnWall) ? state.GetValue(Facing).GetOpposite() : Direction.UP;
        return direction == away ? CountCandles(state) * SignalPerCandle : 0;
    }

    public override int GetDirectSignal(BlockState state, LevelSource levelSource, BlockPos pos,
        Direction direction) => GetSignal(state, levelSource, pos, direction);

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        CandleLighting lighting = state.GetValue(CandleLighting.Property);
        int step = lighting == CandleLighting.Dim ? 1 : lighting == CandleLighting.Ominous ? 2 : 3;
        return CountCandles(state) + (lighting == CandleLighting.None ? 0 : step * Places);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));

    public override BlockState Mirror(BlockState state, Mirror mirror) =>
        state.SetValue(Facing, mirror.Apply(state.GetValue(Facing)));

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        var properties = new Property[] { Facing, OnWall, CandleLighting.Property, Candles[0], Candles[1], Candles[2] };
        return new BlockStateDefinition(this, properties, (uint)properties.Length);
    }

    protected override AABB[] GetBoxes(BlockState state) =>
        CandelabraShapes.GetBoxes(state.GetValue(OnWall), state.GetValue(Facing));

    private protected override Vector3d[] FindFlames(BlockState state) =>
        CandelabraShapes.GetFlames(state.GetValue(OnWall), state.GetValue(Facing), GetMask(state));

    private protected override ItemInstance MakeItem(BlockState state, BlockEntity blockEntity) =>
        CandelabraCandles.MakeItem(blockEntity as CandelabraEntity);

    private protected override void DropParts(Level level, BlockPos pos, BlockState state, BlockEntity blockEntity)
    {
        PopResource(level, pos, new ItemInstance(this));
        if (blockEntity is not CandelabraEntity holder)
            return;
        for (int place = 0; place < Places; ++place)
            if (holder.GetCandle(place) is { } colour)
                PopResource(level, pos, colour.MakeItem(1));
    }

    internal static void ShowCandles(Level level, BlockPos pos, BlockState state, CandelabraEntity holder)
    {
        for (int place = 0; place < Places; ++place)
            state = state.SetValue(Candles[place], holder.GetCandle(place) != null);
        if (CountCandles(state) == 0)
            state = state.SetValue(CandleLighting.Property, CandleLighting.None);
        level.SetBlockAndUpdate(pos, state);
    }

    internal static bool TryFill(Level level, BlockPos pos, CandelabraEntity holder, CandleColour colour)
    {
        for (int i = 0; i < Places; ++i)
        {
            if (holder.GetCandle(i) != null)
                continue;
            Fit(level, pos, level.GetBlockState(pos), holder, i, colour);
            return true;
        }

        return false;
    }

    private static void Fit(Level level, BlockPos pos, BlockState state, CandelabraEntity holder, int place,
        CandleColour colour)
    {
        holder.SetCandle(place, colour);
        ShowCandles(level, pos, state, holder);
        CandlePlacing.PlaySound(level, pos);
    }

    private static bool Swap(Level level, BlockPos pos, BlockState state, Player player, ItemInstance held, int place)
    {
        if (level.IsClientSide || level.GetBlockEntity(pos) is not CandelabraEntity holder)
            return true;
        CandleColour present = holder.GetCandle(place);
        CandleColour added = CandleColour.Of(held);
        if (present != null ? !player.IsSneaking() : added == null)
            return true;
        Fit(level, pos, state, holder, place, present == null ? added : null);
        if (present != null)
            CandlePlacing.GiveBack(player, present);
        else if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return true;
    }

    private static CandleLighting FindLighting(BlockState state, ItemInstance held)
    {
        if (state.GetValue(CandleLighting.Property) != CandleLighting.Normal)
            return null;
        if (held.GetItem() == Items.Redstone)
            return CandleLighting.Dim;
        return held.GetItem() is ScepterItem or Ominous.ExanimateEssenceItem ? CandleLighting.Ominous : null;
    }

    private static int FindPlace(BlockState state, float hitX, float hitZ)
    {
        float along = state.GetValue(Facing).Axis == DirectionAxis.Z ? hitX : hitZ;
        if (along <= SplitLow)
            return 0;
        return along <= SplitHigh ? 1 : 2;
    }

    private static int GetMask(BlockState state)
    {
        int mask = 0;
        for (int place = 0; place < Places; ++place)
            if (state.GetValue(Candles[place]))
                mask |= 1 << place;
        return mask;
    }

    private static int CountCandles(BlockState state) => System.Numerics.BitOperations.PopCount((uint)GetMask(state));

    private static bool HasFloor(Level level, BlockPos pos) => CanSupportCenter(level, pos.Below(), Direction.UP);

    private static bool HasWall(Level level, BlockPos pos, Direction side) =>
        CanSupportCenter(level, pos.Relative(side), side.GetOpposite());

    private static Direction FindWall(Level level, BlockPos pos, Direction preferred)
    {
        Direction side = preferred;
        for (int i = 0; i < CandelabraShapes.Sides; ++i)
        {
            if (HasWall(level, pos, side))
                return side;
            side = side.GetClockWise();
        }

        return null;
    }

    private void UpdateSupport(Level level, BlockPos pos, BlockState state) =>
        level.UpdateNeighborsAt(state.GetValue(OnWall) ? pos.Relative(state.GetValue(Facing)) : pos.Below(), this,
            false);
}
