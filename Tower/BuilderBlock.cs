using ArcTwilightForest.Notices;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Tower;

public sealed class BuilderBlock : Block, IEntityBlock
{
    private const int Glow = 4;
    private const int StartTicks = 4;
    private const float Volume = 0.3f;
    private const float Pitch = 0.6f;

    internal BuilderBlock() : base(Material.Wood, MaterialColor.Sand)
    {
        BlockEntity = true;
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Phase, BuilderPhase.Inactive));
    }

    internal static EnumProperty<BuilderPhase> Phase { get; } = new("state", typeof(BuilderPhase), BuilderPhase.All);

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightDevices.BuilderType.Instantiate();

    public override int GetLightEmission(BlockState state)
    {
        return state.GetValue(Phase) == BuilderPhase.Active ? Glow : 0;
    }

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override void OnPlace(Level level, BlockPos pos, BlockState state) => Follow(level, pos, state);

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        Follow(level, pos, state);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide || level.GetBlockEntity(pos) is not BuilderBlockEntity builder)
            return;
        if (state.GetValue(Phase) == BuilderPhase.Active)
        {
            if (level.HasNeighborSignal(pos))
                builder.Start();
            return;
        }

        builder.Reset();
        BuiltBlock.DissolveAround(level, pos);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        BuiltBlock.DissolveAround(level, pos);
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (state.GetValue(Phase) == BuilderPhase.Active)
            RedSparks.Surround(level, pos);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Phase }, 1);
    }

    private void Follow(Level level, BlockPos pos, BlockState state)
    {
        if (level.IsClientSide)
            return;
        BuilderPhase phase = state.GetValue(Phase);
        bool isPowered = level.HasNeighborSignal(pos);
        if (isPowered ? phase != BuilderPhase.Inactive : phase == BuilderPhase.Inactive)
            return;
        level.SetBlockAndUpdate(pos, state.SetValue(Phase, isPowered ? BuilderPhase.Active : BuilderPhase.Inactive));
        if (phase == BuilderPhase.Timeout)
            return;
        level.PlaySound(null, pos, isPowered ? TwilightSounds.BuilderOn : TwilightSounds.BuilderOff,
            SoundSource.Blocks, Volume, Pitch, TwilightSounds.Range);
        level.AddToTickNextTick(pos, this, StartTicks);
    }
}
