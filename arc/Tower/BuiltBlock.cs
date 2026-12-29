using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Tower;

public sealed class BuiltBlock : Block
{
    private const int DissolveTicks = 10;
    private const float Volume = 0.3f;
    private const float StartPitch = 0.6f;
    private const float EndPitch = 0.5f;

    internal BuiltBlock() : base(Material.Wood)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(VanishingBlock.Active, false));
    }

    public override bool IsSolidRender(BlockState state) => false;

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide || !state.GetValue(VanishingBlock.Active))
            return;
        level.SetBlockAndUpdate(pos, GameBlocks.Air.DefaultBlockState);
        PlayReplace(level, pos, EndPitch);
        DissolveAround(level, pos);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { VanishingBlock.Active }, 1);
    }

    internal static void DissolveAround(Level level, BlockPos pos)
    {
        if (level.IsClientSide)
            return;
        foreach (Direction side in Direction.Values)
        {
            BlockPos next = pos.Relative(side);
            BlockState state = level.GetBlockState(next);
            if (state.GetBlock() is not BuiltBlock || state.GetValue(VanishingBlock.Active))
                continue;
            level.SetBlockAndUpdate(next, state.SetValue(VanishingBlock.Active, true));
            PlayReplace(level, next, StartPitch);
            level.AddToTickNextTick(next, state.GetBlock(), DissolveTicks);
        }
    }

    private static void PlayReplace(Level level, BlockPos pos, float pitch)
    {
        level.PlaySound(null, pos, TwilightSounds.BuilderReplace, SoundSource.Blocks, Volume, pitch,
            TwilightSounds.Range);
    }
}
