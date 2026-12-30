using System.Collections.Generic;
using ArcTwilightForest.Building;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Portals;

public sealed class TwilightPortalBlock : Block
{
    private const int EffectChances = 100;
    private const int BlockedChances = 80;
    private const int Specks = 4;
    private const float WhooshVolume = 0.5f;
    private const float WhooshRange = 16.0f;

    private static readonly AABB s_shape = PixelBox.Make(0, 0, 0, 16, 13, 16);

    internal TwilightPortalBlock() : base(Material.Portal)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(OneWay, false));
    }

    internal static BooleanProperty OneWay { get; } = (BooleanProperty)BooleanProperty.Create("is_one_way");

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { OneWay }, 1);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return state.GetValue(OneWay) ? s_shape : null;
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        if (state.GetValue(OneWay))
            base.AddCollisionAABBs(state, level, pos, entityBox, collidingBoxes, entity, isActualState);
    }

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsWaterBlocking() => true;

    public override bool CanContainLiquid(BlockState state) => false;

    public override int GetResourceCount(Random random) => 0;

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return ItemInstance.Empty;
    }

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return BlockFaceShape.Undefined;
    }

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return direction == Direction.UP;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide || IsEnclosed(state, level, pos))
            return;
        level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, GetStateId(state));
        level.SetBlockAndUpdate(pos, GameBlocks.Water.DefaultBlockState);
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (state.GetValue(OneWay) || entity.IsPassenger() || entity.IsVehicle() || !entity.CanChangeDimensions())
            return;
        if (level.IsClientSide)
            entity.HandleInsidePortal(pos);
        else
            PortalWaits.Touch(entity);
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        int chance = random.NextInt(EffectChances);
        if (state.GetValue(OneWay) && chance < BlockedChances)
            return;
        if (chance == 0)
        {
            level.PlayLocalSound(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, TwilightSounds.PortalWhoosh,
                SoundSource.Blocks, WhooshVolume, random.NextFloat() * 0.4f + 0.8f, false, WhooshRange);
        }

        for (int i = 0; i < Specks; ++i)
        {
            level.AddParticle(ParticleType.ParticlePortal, pos.X + random.NextFloat(), pos.Y + 1.0,
                pos.Z + random.NextFloat(), (random.NextFloat() - 0.5) * 0.5, random.NextFloat(),
                (random.NextFloat() - 0.5) * 0.5, System.Array.Empty<int>());
        }
    }

    private static bool IsEnclosed(BlockState state, Level level, BlockPos pos)
    {
        if (!ForestPlantBlock.HasSolidTop(level, pos.Below()))
            return false;
        foreach (Direction side in PortalPool.Sides)
        {
            BlockState beside = level.GetBlockState(pos.Relative(side));
            if (beside != state && !PortalPool.IsEdge(beside))
                return false;
        }

        return true;
    }
}
