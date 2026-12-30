using System;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Enchanting;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Projectiles;

public sealed class SpikedBall : ForestProjectile
{
    internal const float Width = 0.6f;
    private const string StackTag = "BlockAndChainStack";
    private const string ReturningTag = "IsReturning";
    private const int NoThrower = -1;
    private const int LongestStuck = 100;
    private const double LongestChain = 16.0;
    private const double CatchDistance = 2.0;
    private const double StuckMotion = 0.003;
    private const float Speed = 1.5f;
    private const double ReturnSpeed = 2.0;
    private const float ReturnGain = 0.03f;
    private const float Fall = 0.05f;
    private const double Bounce = 0.6;
    private const float Damage = 10.0f;
    private const int HurryTicks = 60;
    private const int ShieldWear = 5;
    private const int MostSmashWear = 3;
    private const float TurnShare = 0.2f;
    private const float KnockVolume = 0.125f;

    private static EntityDataAccessor<int> s_thrower;
    private static EntityDataAccessor<bool> s_returning;

    private ItemInstance _stack = ItemInstance.Empty;
    private Vector3d _launch;
    private int _stuckTime;
    private int _smashed;
    private bool _hasHit;

    public SpikedBall(Level level) : base(level)
    {
        SetSize(Width, Width);
        NoCulling = true;
    }

    internal SpikedBall(Level level, LivingEntity owner, ItemInstance stack) : base(level, owner)
    {
        SetSize(Width, Width);
        NoCulling = true;
        _stack = stack;
        EntityData.Set(s_thrower, owner.Id, true);
        ShootFromRotation(owner, owner.XRot, owner.YRot, 0.0f, Speed, 1.0f);
    }

    internal LivingEntity Thrower => Level.GetEntity(EntityData.Get(s_thrower)) as LivingEntity;

    private bool IsReturning
    {
        get => EntityData.Get(s_returning);
        set => EntityData.Set(s_returning, value, true);
    }

    internal static void DefineData()
    {
        ulong type = TwilightProjectiles.SpikedBallType.GetGameType();
        s_thrower = SynchedEntityData.DefineId(type, EntityType.Entity, EntityDataSerializers.Int);
        s_returning = SynchedEntityData.DefineId(type, EntityType.Entity, EntityDataSerializers.Boolean);
    }

    public override ulong GetType() => TwilightProjectiles.SpikedBallType.GetGameType();

    public override void DefineSynchedData()
    {
        EntityData.Define(s_thrower, NoThrower);
        EntityData.Define(s_returning, false);
    }

    public override bool CanChangeDimensions() => false;

    public override float GetGravity() => Fall;

    public override void Shoot(double x, double y, double z, float velocity, float inaccuracy)
    {
        base.Shoot(x, y, z, velocity, inaccuracy);
        _launch = new Vector3d(Xd, Yd, Zd);
    }

    public override void Tick()
    {
        base.Tick();
        if (IsReturning && Thrower is { } puller)
            FacePuller(puller);
        if (Level.IsClientSide || Removed)
            return;
        LivingEntity owner = GetOwner();
        if (owner == null || owner.Removed || !owner.IsAlive() || owner.Level != Level)
        {
            Remove();
            return;
        }

        double distance = DistanceTo(owner);
        if (!IsReturning && (IsStuck() || distance > LongestChain))
            IsReturning = true;
        if (IsReturning)
            Return(owner, distance);
    }

    public override void Remove()
    {
        base.Remove();
        if (Owner != null && Owner.IsUsingItem() && Owner.UseItem.GetItem() is ChainBlockItem)
            Owner.StopUsingItem();
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.Put(StackTag, _stack.Save(new CompoundTag()));
        tag.PutBoolean(ReturningTag, IsReturning);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        _stack = new ItemInstance(tag.GetCompound(StackTag));
        IsReturning = tag.GetBoolean(ReturningTag);
    }

    protected override void HitEntity(Entity target)
    {
        LivingEntity owner = GetOwner();
        if (Level.IsClientSide || target == owner)
            return;
        if (target is Player guard && guard.IsUsingItem() && guard.UseItem.GetItem() is ShieldItem)
        {
            guard.UseItem.HurtAndBreak(ShieldWear, guard);
            guard.DisableShield(true);
        }

        float damage = Damage - DestructionEnchantment.GetWeakening(_stack);
        if (!target.Hurt(ForestStrike.Spike(this, owner), damage))
            return;
        PlaySound(TwilightSounds.ChainHit, 1.0f, Random.NextFloat());
        _hasHit = true;
        IsReturning = true;
        TickCount += HurryTicks;
        if (owner != null)
            _stack.HurtAndBreak(1, owner);
    }

    protected override void HitBlock(HitResult wall)
    {
        if (Level.IsClientSide || _stack.IsEmpty())
            return;
        var smasher = GetOwner() as Player;
        if (!ChainSmash.CanBreak(smasher, wall.AsBlockPos, _stack) || _smashed >= ChainSmash.Most)
            Rebound(wall.Direction);
        _smashed = ChainSmash.Smash(smasher, wall.AsBlockPos, _stack, _smashed);
    }

    private bool IsStuck()
    {
        double x = Math.Abs(X - XOld);
        double z = Math.Abs(Z - ZOld);
        if ((x > 0.0 || z > 0.0) && x < StuckMotion && z < StuckMotion)
            ++_stuckTime;
        return _stuckTime >= LongestStuck;
    }

    private void Return(LivingEntity owner, double distance)
    {
        if (distance < CatchDistance)
        {
            if (_smashed > 0)
                _stack.HurtAndBreak(Math.Min(_smashed, MostSmashWear), owner);
            Remove();
            return;
        }

        var back = new Vector3d(owner.X - X, owner.Y + owner.GetEyeHeight() - Y, owner.Z - Z);
        double pull = Math.Min(TickCount * ReturnGain, 1.0f);
        Vector3d motion = _launch * (1.0 - pull) + back.Normalize() * (ReturnSpeed * pull);
        (Xd, Yd, Zd) = (motion.X, motion.Y - Fall, motion.Z);
    }

    private void Rebound(Direction direction)
    {
        if (!IsReturning && !_hasHit)
            PlaySound(TwilightSounds.ChainCollide, KnockVolume, Random.NextFloat());
        IsReturning = true;
        _launch *= Bounce;
        _launch = new Vector3d(Reflect(_launch.X, direction.StepX), Reflect(_launch.Y, direction.StepY),
            Reflect(_launch.Z, direction.StepZ));
    }

    private static double Reflect(double motion, int step) => motion * step < 0.0 ? motion * -Bounce : motion;

    private void FacePuller(LivingEntity puller)
    {
        var away = new Vector3d(X - puller.X, Y - puller.Y - puller.GetEyeHeight(), Z - puller.Z);
        Vector3d facing = (away.Normalize() - new Vector3d(Xd, Yd, Zd).Normalize()) * 0.5;
        double flat = Math.Sqrt(facing.X * facing.X + facing.Z * facing.Z);
        XRot = Turn(XRotO, Math.Atan2(facing.Y, flat));
        YRot = Turn(YRotO, Math.Atan2(facing.X, facing.Z));
    }

    private static float Turn(float from, double towards) =>
        from + Mth.WrapDegrees((float)towards * Mth.RadToDeg - from) * TurnShare;
}
