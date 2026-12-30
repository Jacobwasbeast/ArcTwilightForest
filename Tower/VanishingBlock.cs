using ArcTwilightForest.Notices;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Tower;

public class VanishingBlock : Block
{
    protected const float QuietVolume = 0.3f;
    protected const float LowPitch = 0.5f;
    private const float LockedPitch = 0.3f;
    private const float StillResistance = 6000.0f;
    private const int ShortestDelay = 2;
    private const int DelaySpread = 5;

    private readonly int _glow;

    internal VanishingBlock(int glow) : base(Material.Wood, MaterialColor.Sand)
    {
        _glow = glow;
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Active, false));
    }

    internal static BooleanProperty Active { get; } = (BooleanProperty)BooleanProperty.Create("active");

    public override int GetLightEmission(BlockState state) => state.GetValue(Active) ? _glow : 0;

    public override float GetExplosionResistance(BlockState state, LevelSource levelSource, BlockPos pos,
        Entity entity)
    {
        return state.GetValue(Active) ? base.GetExplosionResistance(state, levelSource, pos, entity) : StillResistance;
    }

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData, StringId.TooltipsUse) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => IsStill(state);

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!IsStill(state))
            return false;
        if (level.IsClientSide)
            return true;
        if (VanishingLocks.Hold(level, pos))
            level.PlaySound(null, pos, TwilightSounds.VanishLocked, SoundSource.Blocks, 1.0f, LockedPitch,
                TwilightSounds.Range);
        else
            Activate(level, pos);
        return true;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && IsStill(state) && level.HasNeighborSignal(pos) && !VanishingLocks.Hold(level, pos))
            Activate(level, pos);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide || !state.GetValue(Active))
            return;
        Vanish(level, pos, state);
        foreach (Direction side in Direction.Values)
            Activate(level, pos.Relative(side));
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (state.GetValue(Active))
            RedSparks.Surround(level, pos);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Active }, 1);
    }

    protected virtual bool IsStill(BlockState state) => !state.GetValue(Active);

    protected virtual void Vanish(Level level, BlockPos pos, BlockState state)
    {
        level.SetBlockAndUpdate(pos, GameBlocks.Air.DefaultBlockState);
        level.PlaySound(null, pos, TwilightSounds.Vanish, SoundSource.Blocks, QuietVolume, LowPitch,
            TwilightSounds.Range);
    }

    private static void Activate(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not VanishingBlock block || !block.IsStill(state))
            return;
        level.SetBlockAndUpdate(pos, state.SetValue(Active, true));
        level.AddToTickNextTick(pos, block, ShortestDelay + level.Random.NextInt(DelaySpread));
    }
}
