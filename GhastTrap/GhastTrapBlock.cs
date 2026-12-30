using System;
using ArcTwilightForest.Feats;
using ArcTwilightForest.Sounds;
using ArcTwilightForest.Tower;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.GhastTrap;

public sealed class GhastTrapBlock : Block, IEntityBlock
{
    private const int Glow = 15;
    private const double WitnessReach = 6.0;
    private const double Face = 0.5625;
    private const float StartVolume = 0.3f;
    private const float StartPitch = 0.6f;

    internal GhastTrapBlock() : base(Material.Wood, MaterialColor.Sand)
    {
        BlockEntity = true;
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(VanishingBlock.Active, false));
    }

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightTraps.GhastTrapType.Instantiate();

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override int GetLightEmission(BlockState state) => state.GetValue(VanishingBlock.Active) ? Glow : 0;

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide || state.GetValue(VanishingBlock.Active) || !level.HasNeighborSignal(pos) ||
            level.GetBlockEntity(pos) is not GhastTrapBlockEntity { IsCharged: true })
            return;
        ProgressFeats.TrapSprung.GiveNear(level, pos, WitnessReach);
        level.SetBlockAndUpdate(pos, state.SetValue(VanishingBlock.Active, true));
        level.PlaySound(null, pos, TwilightSounds.JetStart, SoundSource.Blocks, StartVolume, StartPitch,
            TwilightSounds.Range);
    }

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { VanishingBlock.Active }, 1);

    internal static void Sparkle(Level level, BlockPos pos)
    {
        foreach (Direction side in Direction.Values)
        {
            if (!level.IsSolidRender(pos.Relative(side)))
                level.AddParticle(ParticleType.ParticleRedDust, pos.X + Spot(level, side.StepX),
                    pos.Y + Spot(level, side.StepY), pos.Z + Spot(level, side.StepZ), 0.0, 0.0, 0.0,
                    Array.Empty<int>());
        }
    }

    private static double Spot(Level level, int step) => step == 0 ? level.Random.NextFloat() : 0.5 + Face * step;
}
