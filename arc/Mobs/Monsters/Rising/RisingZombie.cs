using System;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcTwilightForest.Mobs.Monsters.Rising;

public sealed class RisingZombie : ForestMonster
{
    internal const int RisenTicks = 130;
    private const int DigRate = 10;
    private const double WakeTolerance = 0.5;
    private const int FewestCrumbs = 5;
    private const int CrumbSpread = 10;

    private static EntityDataAccessor<int> s_ticks;

    public RisingZombie(Level level) : base(level) => Fit();

    internal int Ticks
    {
        get => EntityData.Get(s_ticks);
        private set => EntityData.Set(s_ticks, value, true);
    }

    internal override MobKind Kind => GraveMonsters.RisingZombie;

    internal static void DefineData(ulong type) =>
        s_ticks = SynchedEntityData.DefineId(type, GameEntityType.Monster, EntityDataSerializers.Int);

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_ticks, 0);
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (accessor == s_ticks)
            Fit();
    }

    public override void AiStep()
    {
        base.AiStep();
        if (Ticks > 0)
            Rise();
        else if (!Level.IsClientSide && TickCount % DigRate == 0 && IsWatched())
            Ticks = 1;
    }

    public override bool IsInvisible() => Ticks == 0;

    public override bool IsImmobile() => true;

    public override bool IsInvulnerableTo(DamageSource source) =>
        source == DamageSource.InWall || base.IsInvulnerableTo(source);

    public override void Knockback(Entity attacker, float strength, double x, double z)
    {
    }

    public override bool CanRide(Entity vehicle) => false;

    public override bool IsPushable(Entity entity) => false;

    public override void PushEntities()
    {
    }

    public override void DoPush(Entity entity)
    {
    }

    public override bool IsPushedByWater() => false;

    private void Fit() => SetSize(Kind.Width, Kind.Height * Math.Max(Ticks, 1) / RisenTicks);

    private bool IsWatched()
    {
        double range = GetAttribute(SharedMonsterAttributes.FollowRange).GetValue() / 2.0;
        return Level.GetNearestPlayer(this, range, -1.0) is { } player && Gaze.IsOn(player, this, WakeTolerance);
    }

    private void Rise()
    {
        if (!IsAlive())
            return;
        BlockPos below = new BlockPos(this).Below();
        BlockState ground = Level.GetBlockState(below);
        if (Level.IsClientSide)
        {
            if (!Level.IsEmptyBlock(below))
                ThrowCrumbs(Block.GetStateId(ground));
            return;
        }

        if (++Ticks >= RisenTicks)
        {
            Stand();
            return;
        }

        if (Ticks % DigRate == 0)
            Level.PlaySound(null, new BlockPos(this), ground.GetBlock().GetSoundType().BreakSound,
                SoundSource.Blocks, 1.0f, Random.NextFloat() * 0.15f + 0.7f, TwilightSounds.Range);
    }

    private void Stand()
    {
        var zombie = new Zombie(Level);
        if (!ConvertTo(zombie, true))
            return;
        zombie.SetHealth(GetHealth());
        zombie.YRot = zombie.YRotO = YRot;
    }

    private void ThrowCrumbs(int state)
    {
        int[] ground = { state };
        double x = X + Random.NextDouble() - 0.5;
        double y = Y + Random.NextDouble() * 0.2 + 0.075;
        double z = Z + Random.NextDouble() - 0.5;
        for (int i = Random.NextInt(CrumbSpread) + FewestCrumbs; i > 0; --i)
            Level.AddParticle(ParticleType.ParticleBlockCrack, x + Random.NextDouble() * 0.1 - 0.05, y,
                z + Random.NextDouble() * 0.1 - 0.05, Random.NextDouble() * 0.2 - 0.1,
                Random.NextDouble() * 0.25 + 0.1, Random.NextDouble() * 0.2 - 0.1, ground);
    }
}
