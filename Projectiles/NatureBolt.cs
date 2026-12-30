using Arc.Api.Tags;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Mobs;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Projectiles;

public sealed class NatureBolt : ForestProjectile
{
    private const float Fall = 0.003f;
    private const double TrailSpread = 0.125;
    private const int TrailCount = 5;
    private const float Damage = 2.0f;
    private const int PoisonTicks = 60;
    private const int LongPoisonTicks = 140;
    private const int Leaves = 8;
    private const double LeafSpread = 0.05;
    private const double LeafLift = 0.2;

    private static readonly Tag<Block> s_replaceable =
        TagRegistry.Block(TwilightRegistry.Id("druid_projectile_replaceable"));

    public NatureBolt(Level level) : base(level) => SetSize(TwilightProjectiles.SmallWidth,
        TwilightProjectiles.SmallWidth);

    internal NatureBolt(Level level, LivingEntity owner) : base(level, owner) =>
        SetSize(TwilightProjectiles.SmallWidth, TwilightProjectiles.SmallWidth);

    public override ulong GetType() => TwilightProjectiles.NatureBoltType.GetGameType();

    public override float GetGravity() => Fall;

    public override void Tick()
    {
        base.Tick();
        if (Level.IsClientSide)
            Trail(ParticleType.ParticleHappyVillager, TrailSpread, 0.0, TrailCount);
    }

    protected override void HitBlock(HitResult wall)
    {
        if (!Level.IsClientSide && Griefing.IsAllowed(Level))
            Overgrow(wall.AsBlockPos);
        Burst();
    }

    protected override void HitEntity(Entity target)
    {
        LivingEntity owner = GetOwner();
        if (!Level.IsClientSide && target is LivingEntity victim &&
            (owner == null || (target != owner && target != owner.GetVehicle())) &&
            victim.Hurt(ForestStrike.LeafBrain(this, owner), Damage) &&
            Level.GetDifficulty() != Difficulty.Peaceful)
        {
            int ticks = Level.GetDifficulty() == Difficulty.Hard ? LongPoisonTicks : PoisonTicks;
            victim.AddEffect(new MobEffectInstance(MobEffects.Poison, ticks), null);
        }

        Burst();
    }

    protected override void ShowBurst()
    {
        int[] leaf = { Block.GetStateId(Blocks.OakLeaves.DefaultBlockState) };
        for (int i = 0; i < Leaves; ++i)
            Level.AddParticle(ParticleType.ParticleBlockCrack, X, Y, Z, Random.NextGaussian() * LeafSpread,
                Random.NextDouble() * LeafLift, Random.NextGaussian() * LeafSpread, leaf);
    }

    private void Overgrow(BlockPos pos)
    {
        BlockState state = Level.GetBlockState(pos);
        if (state.GetBlock() is IBonemealableBlock plant && plant.IsValidBonemealTarget(Level, pos, state, false))
            plant.PerformBonemeal(Level, Random, pos, state);
        else if (state.IsSolidRender() && s_replaceable.Contains(state.GetBlock()) &&
                 Griefing.CanBreak(Level, pos, state))
            Level.SetBlockAndUpdate(pos,
                Blocks.BirchLeaves.DefaultBlockState.SetValue(LeafBlock.Decayable, false));
    }
}
