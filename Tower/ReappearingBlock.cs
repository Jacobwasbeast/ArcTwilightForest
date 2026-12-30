using System.Collections.Generic;
using ArcTwilightForest.Building;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Tower;

public sealed class ReappearingBlock : VanishingBlock
{
    private const int Glow = 4;
    private const int GoneTicks = 80;
    private const int WarningTicks = 15;
    private const float ReturnPitch = 0.3f;
    private static readonly AABB s_trace = PixelBox.Make(6, 6, 6, 10, 10, 10);

    internal ReappearingBlock() : base(Glow) => RegisterDefaultState(DefaultBlockState.SetValue(Vanished, false));

    private static BooleanProperty Vanished { get; } = (BooleanProperty)BooleanProperty.Create("vanished");

    public override int GetLightEmission(BlockState state) => Glow;

    public override bool IsSolidRender(BlockState state) => !state.GetValue(Vanished);

    public override bool IsCubeShaped(BlockState state) => !state.GetValue(Vanished);

    public override bool IsViewBlocking(BlockState state) => !state.GetValue(Vanished);

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return state.GetValue(Vanished) ? s_trace : base.GetShape(state, levelSource, pos);
    }

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return state.GetValue(Vanished) ? null : base.GetClipAABB(state, levelSource, pos);
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        if (!state.GetValue(Vanished))
            base.AddCollisionAABBs(state, level, pos, entityBox, collidingBoxes, entity, isActualState);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (!state.GetValue(Vanished))
        {
            base.Tick(level, pos, state, random);
            return;
        }

        if (level.IsClientSide)
            return;
        if (state.GetValue(Active))
        {
            level.SetBlockAndUpdate(pos, DefaultBlockState);
            level.PlaySound(null, pos, TwilightSounds.Reappear, SoundSource.Blocks, QuietVolume, ReturnPitch,
                TwilightSounds.Range);
            return;
        }

        level.SetBlockAndUpdate(pos, state.SetValue(Active, true));
        level.AddToTickNextTick(pos, this, WarningTicks);
        PlayPoof(level, pos);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Active, Vanished }, 2);
    }

    protected override bool IsStill(BlockState state) => !state.GetValue(Vanished) && base.IsStill(state);

    protected override void Vanish(Level level, BlockPos pos, BlockState state)
    {
        level.SetBlockAndUpdate(pos, state.SetValue(Active, false).SetValue(Vanished, true));
        level.AddToTickNextTick(pos, this, GoneTicks);
        PlayPoof(level, pos);
    }

    private static void PlayPoof(Level level, BlockPos pos)
    {
        level.PlaySound(null, pos, TwilightSounds.ReappearPoof, SoundSource.Blocks, QuietVolume, LowPitch,
            TwilightSounds.Range);
    }
}
