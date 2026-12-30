using ArcTwilightForest.Notices;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.MagicWood;

public abstract class LogCoreBlock : RotatedPillarBlockImpl
{
    protected const int Range = 16;
    protected const int TickRate = 20;
    private const int ActiveLight = 15;
    private const int ActiveBit = 1;

    private readonly MaterialColor _bark;

    protected LogCoreBlock(MaterialColor heart, MaterialColor bark) : base(Material.Wood, heart)
    {
        _bark = bark;
        RegisterDefaultState(DefaultBlockState.SetValue(Active, false));
    }

    internal static BooleanProperty Active { get; } =
        (BooleanProperty)BooleanProperty.Create("active");

    public override int GetLightEmission(BlockState state) => state.GetValue(Active) ? ActiveLight : 0;

    public override MaterialColor GetMapColor(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return GetAxis(state) == DirectionAxis.Y ? MaterialColor : _bark;
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        level.AddToTickNextTick(pos, this, TickRate);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        LeafSupport.CheckAround(level, pos);
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData, StringId.TooltipsUse) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => true;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (level.IsClientSide)
            return true;
        bool active = !state.GetValue(Active);
        level.SetBlockAndUpdate(pos, state.SetValue(Active, active));
        if (active)
            level.AddToTickNextTick(pos, this, TickRate);
        return true;
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide || !state.GetValue(Active))
            return;
        Work(level, pos, random);
        level.AddToTickNextTick(pos, this, TickRate);
    }

    public override BlockState GetBlockState(int data)
    {
        return base.GetBlockState(data).SetValue(Active, (data & ActiveBit) != 0);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        return base.ConvertBlockStateToLegacyData(state) | (state.GetValue(Active) ? ActiveBit : 0);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { RotatedPillarBlockAxisProperty, Active }, 2);
    }

    protected abstract void Work(Level level, BlockPos pos, Random random);

    protected static BlockPos PickNear(BlockPos pos, Random random)
    {
        return pos.Offset(random.NextInt(Range * 2 + 1) - Range, random.NextInt(Range * 2 + 1) - Range,
            random.NextInt(Range * 2 + 1) - Range);
    }
}
