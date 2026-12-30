using System;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Scepters;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Ominous;

public sealed class OminousFireBlock : Block
{
    private const int CrackleOdds = 24;
    private const int SmokePuffs = 3;
    private const float Damage = 1.0f;
    private static readonly AABB s_shape = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 0.0625, 1.0);

    internal OminousFireBlock() : base(Material.Fire, MaterialColor.ColorPurple) => DerivedInit();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => NullAABB;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool CanContainLiquid(BlockState state) => false;

    public override bool MayReplaceWithPlace(LevelSource levelSource, BlockPos pos) => true;

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Destroy;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Undefined;

    public override bool MayPlace(Level level, BlockPos pos) => CanSurvive(level, pos, DefaultBlockState);

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state) =>
        level.GetBlockState(pos.Below()).GetBlockFaceShape(level, pos.Below(), Direction.UP) == BlockFaceShape.Solid;

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && !CanSurvive(level, pos, state))
            level.RemoveBlock(pos);
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (!level.IsClientSide && entity is LivingEntity living && living.GetMobType() != MobType.Undead)
            living.Hurt(TwilightDamage.OminousFire, Damage);
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (random.NextInt(CrackleOdds) == 0)
            level.PlayLocalSound(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, SoundEvents.FireAmbient, SoundSource.Blocks,
                1.0f + random.NextFloat(), random.NextFloat() * 0.7f + 0.3f, false, TwilightSounds.Range);
        for (int i = 0; i < SmokePuffs; ++i)
            level.AddParticle(ParticleType.ParticleLargeSmoke, pos.X + random.NextDouble(),
                pos.Y + random.NextDouble() * 0.5 + 0.5, pos.Z + random.NextDouble(), 0.0, 0.0, 0.0,
                Array.Empty<int>());
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state) =>
        new(TwilightScepters.ExanimateEssence);

    public override Item GetResource(BlockState state, Random random, int lootBonus) => null;

    public override int GetResourceCount(Random random) => 0;
}
