using System;
using System.Collections.Generic;
using ArcTwilightForest.Building;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Sounds;
using ArcTwilightForest.Tower;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Castle;

public sealed class CastleDoorBlock : Block
{
    private const int ShortestDelay = 2;
    private const int DelaySpread = 5;
    private const int GoneTicks = 80;
    private const int SparkCount = 64;
    private const double SparkSpread = 0.3;
    private const double SparkSpeed = 0.2;
    private const float Volume = 0.125f;
    private const float PitchSpread = 0.25f;
    private const float VanishPitch = 1.75f;
    private const float ReturnPitch = 1.25f;
    private static readonly AABB s_trace = PixelBox.Make(6, 6, 6, 10, 10, 10);

    internal CastleDoorBlock() : base(Material.Stone, MaterialColor.ColorLightBlue)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(VanishingBlock.Active, false).SetValue(Vanished, false));
    }

    private static BooleanProperty Vanished { get; } = (BooleanProperty)BooleanProperty.Create("vanish");

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => !state.GetValue(Vanished);

    public override bool IsViewBlocking(BlockState state) => !state.GetValue(Vanished);

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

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

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        BlockState beside = levelSource.GetBlockState(pos.Relative(direction));
        return (beside.GetBlock() is not CastleDoorBlock || beside.GetValue(Vanished) != state.GetValue(Vanished))
               && base.ShouldRenderFace(state, levelSource, pos, direction);
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData, StringId.TooltipsOpen) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => IsStill(state);

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!IsStill(state))
            return false;
        if (!level.IsClientSide)
            Activate(level, pos, state);
        return true;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && block is not CastleDoorBlock && IsStill(state) && level.HasNeighborSignal(pos))
            Activate(level, pos, state);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide)
            return;
        bool isActive = state.GetValue(VanishingBlock.Active);
        if (state.GetValue(Vanished))
        {
            if (isActive)
                level.SetBlockAndUpdate(pos, DefaultBlockState);
            else
                Activate(level, pos, state);
            Play(level, pos, TwilightSounds.DoorReappear, ReturnPitch);
        }
        else if (isActive)
        {
            Vanish(level, pos, state);
        }
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { VanishingBlock.Active, Vanished }, 2);
    }

    private void Vanish(Level level, BlockPos pos, BlockState state)
    {
        level.SetBlockAndUpdate(pos, state.SetValue(Vanished, true).SetValue(VanishingBlock.Active, false));
        level.AddToTickNextTick(pos, this, GoneTicks);
        Play(level, pos, TwilightSounds.DoorVanish, VanishPitch);
        level.SendParticles(TwilightCastle.Annihilate, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, SparkCount, SparkSpread,
            SparkSpread, SparkSpread, SparkSpeed, Array.Empty<int>());
        foreach (Direction side in Direction.Values)
        {
            BlockPos next = pos.Relative(side);
            BlockState beside = level.GetBlockState(next);
            if (beside.GetBlock() is CastleDoorBlock && IsStill(beside))
                Activate(level, next, beside);
        }
    }

    private static void Activate(Level level, BlockPos pos, BlockState state)
    {
        level.SetBlockAndUpdate(pos, state.SetValue(VanishingBlock.Active, true));
        level.AddToTickNextTick(pos, state.GetBlock(), ShortestDelay + level.Random.NextInt(DelaySpread));
    }

    private static void Play(Level level, BlockPos pos, SoundEvent sound, float pitch)
    {
        level.PlaySound(null, pos, sound, SoundSource.Blocks, Volume, pitch + level.Random.NextFloat() * PitchSpread,
            TwilightSounds.Range);
    }

    private static bool IsStill(BlockState state)
    {
        return !state.GetValue(Vanished) && !state.GetValue(VanishingBlock.Active);
    }
}
