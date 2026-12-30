using System;
using System.Collections.Generic;
using ArcTwilightForest.Geometry;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

public sealed class Hydra : ForestBoss, IMultiEntityMob
{
    internal const int Heads = 7;
    private const string HeadsTag = "NumHeads";
    private const string NamesTag = "HeadNames";
    private const int HomeRadius = 20;
    private const double Health = 360.0;
    private const double Pace = 0.28;
    private const int Reward = 511;
    private const float Volume = 2.0f;
    private const float Armour = 8.0f;
    private const float WeakMouth = 0.5f;
    private const double DamageRangeSqr = 400.0;
    private const double MortarRangeSqr = 600.0;
    private const int TicksBeforeHealing = 1000;
    private const int HealInterval = 5;
    private const double Sight = 48.0;
    private const int ChaseTicks = 100;
    private const int ChaseSpread = 20;
    private const float NoticeChance = 0.7f;
    private const float StirChance = 0.05f;
    private const float StirSpeed = 20.0f;
    private const float HeadTurn = 10.0f;
    private const int MaxPitch = 500;
    private const int SmashInterval = 3;
    private const int FloorInterval = 20;
    private const float SteadyFloor = 0.6f;
    private const double BodyReach = 3.0;
    private const double TailReach = 10.5;
    private const double ShoveForce = 8.0;
    private const double ShoveLift = 0.2;
    private const int HeadDeathGap = 20;
    private const int DeathTicks = 200;
    private const int DeathPuffs = 10;
    private const double PuffDrift = 0.02;

    private static readonly EntityDataAccessor<int>[] s_heads = new EntityDataAccessor<int>[Heads];
    private static EntityDataAccessor<CompoundTag> s_names;

    private readonly HydraHead[] _heads = new HydraHead[Heads];
    private readonly HydraTactics _tactics;
    private readonly HydraPart _body;
    private readonly HydraPart _tail;
    private readonly List<Entity> _parts = new();
    private readonly List<Entity> _touched = new();
    private float _stir;
    private int _unhurtTicks;
    private int _chaseTicks;

    public Hydra(Level level) : base(level)
    {
        _parts.Add(_body = new HydraPart(this, "body", 6.0f, 6.0f));
        _parts.Add(_tail = new HydraPart(this, "tail", 6.0f, 2.0f));
        for (int i = 0; i < Heads; ++i)
        {
            HydraHead head = _heads[i] = new HydraHead(this, i);
            _parts.Add(head.Skull);
            _parts.AddRange(head.Neck);
        }

        _body.Activate();
        _tail.Activate();
        _tactics = new HydraTactics(this, _heads);
        ExperienceReward = Reward;
        NoCulling = true;
    }

    internal override BossKind Boss => TwilightBosses.Hydra;

    internal HydraHead[] AllHeads => _heads;

    protected override bool IsDeathOver => DeathTime >= DeathTicks;

    internal static void DefineData(ulong type)
    {
        DefineHome(type);
        for (int i = 0; i < Heads; ++i)
            s_heads[i] = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Int);
        s_names = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.CompoundTag);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        for (int i = 0; i < Heads; ++i)
            EntityData.Define(s_heads[i], (int)HeadState.Dead);
        EntityData.Define(s_names, new CompoundTag());
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (!Level.IsClientSide || _heads == null)
            return;
        for (int i = 0; i < Heads; ++i)
            if (accessor.Id == s_heads[i].Id)
                _heads[i]?.Unpack(EntityData.Get(s_heads[i]));
    }

    public override void RegisterGoals()
    {
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, 0.0);
    }

    public override List<Entity> GetSubEntities() => _parts;

    public Level GetLevel() => Level;

    public void GetInteractTooltip(MultiEntityMobPart part, EntityTooltipDataHolder holder)
    {
        GetInteractTooltip(holder);
    }

    public override float GetSoundVolume() => Volume;

    public override int GetMaxHeadXRot() => MaxPitch;

    public override bool IsPickable() => false;

    public override bool IsPushable(Entity entity) => false;

    public override void PushEntities()
    {
    }

    public override void Knockback(Entity attacker, float strength, double x, double z)
    {
    }

    public override bool IsOnFire() => false;

    public override float TickHeadTurn(float bodyRot, float turned)
    {
        YBodyRot += Mth.WrapDegrees(bodyRot - YBodyRot) * 0.3f;
        float lag = Mth.WrapDegrees(YRot - YBodyRot);
        bool isBackwards = lag is < -90.0f or >= 90.0f;
        lag = Math.Clamp(lag, -75.0f, 75.0f);
        YBodyRot = YRot - lag;
        if (Math.Abs(lag) > 50.0f)
            YBodyRot += lag * 0.2f;
        return isBackwards ? -turned : turned;
    }

    public override void AiStep()
    {
        WideMobs.Watch(this);
        ClearFire();
        _body.Advance();
        _tail.Advance();
        for (int i = 0; i < Heads; ++i)
        {
            _heads[i].Tick();
            if (!Level.IsClientSide)
                EntityData.Set(s_heads[i], _heads[i].Pack(), true);
        }

        ++_unhurtTicks;
        base.AiStep();
        DragBehind(_body, BodyReach);
        DragBehind(_tail, TailReach);
        if (HurtTime > 0)
            return;
        Shove(_body);
        Shove(_tail);
    }

    public override void CustomServerAiStep()
    {
        base.CustomServerAiStep();
        SetXxa(0.0f);
        SetZza(0.0f);
        if (_unhurtTicks > TicksBeforeHealing && _unhurtTicks % HealInterval == 0)
            Heal(1.0f);
        foreach (HydraHead head in _heads)
            if (head.IsWornOut)
                Behead(head);
        LookForPlayers();
        Trample();
        if (GetTarget() is { } target)
            Attack(target);
        else
            Stir();
        _tactics.AttackBystanders();
    }

    public override bool Hurt(DamageSource source, float damage) =>
        source.BypassInvulFlag && base.Hurt(source, damage);

    public bool Hurt(MultiEntityMobPart part, DamageSource source, float amount)
    {
        if (!Level.IsClientSide && source == DamageSource.InWall)
            Smash(part.BoundingBox);
        if (IsOwn(source.GetEntity()) || IsOwn(source.GetDirectEntity()) || IsOutOfRange(source))
            return false;
        HydraHead head = (part as HydraFlesh)?.Head;
        if (head is { IsDead: true })
            return false;
        bool isSkull = head?.Skull == part;
        float dealt = isSkull && head.Mouth > WeakMouth ? amount : (float)Math.Round(amount / Armour);
        if (isSkull)
            head.AddDamage(dealt);
        if (!base.Hurt(source, dealt))
            return false;
        _unhurtTicks = 0;
        return true;
    }

    public override void TickDeath()
    {
        if (!Level.IsClientSide)
            LoseHeads(DeathTime + 1);
        base.TickDeath();
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        int active = 0;
        for (int i = 0; i < Heads; ++i)
            if (_heads[i].IsActive)
                active |= 1 << i;
        tag.PutByte(HeadsTag, (byte)active);
        tag.Put(NamesTag, EntityData.Get(s_names).Copy());
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        int active = tag.GetByte(HeadsTag);
        for (int i = 0; i < Heads; ++i)
            if ((active & (1 << i)) != 0)
                _heads[i].SwitchTo(HeadState.Idle);
        EntityData.Set(s_names, tag.GetCompound(NamesTag), true);
    }

    internal string GetHeadName(HydraHead head) => EntityData.Get(s_names).GetString(GetKey(head));

    internal void NameHead(HydraHead head, string name)
    {
        if (GetHeadName(head) == name)
            return;
        var names = (CompoundTag)EntityData.Get(s_names).Copy();
        names.PutString(GetKey(head), name);
        EntityData.Set(s_names, names, true);
    }

    private protected override HomeArea MakeHome() => new(HomeRadius);

    protected override Block PickChest() => TwilightRegistry.FindBlock("mangrove_chest");

    protected override void ShowDeath()
    {
        for (int i = 0; i < DeathPuffs; ++i)
            Level.AddParticle(Random.NextBoolean() ? ParticleType.ParticleLargeExplode : ParticleType.ParticleExplode,
                X + (Random.NextFloat() * 2.0f - 1.0f) * _body.BbWidth, Y + Random.NextFloat() * _body.BbHeight,
                Z + (Random.NextFloat() * 2.0f - 1.0f) * _body.BbWidth, Random.NextGaussian() * PuffDrift,
                Random.NextGaussian() * PuffDrift, Random.NextGaussian() * PuffDrift, Array.Empty<int>());
    }

    private static string GetKey(HydraHead head) => ((char)('0' + head.Number)).ToString();

    private bool IsOwn(Entity entity) =>
        entity != null && (entity == this || (entity is HydraPart part && part.LockParent() == this));

    private bool IsOutOfRange(DamageSource source)
    {
        return source.GetEntity() is { } attacker && DistanceToSqr(attacker) >
            (source.GetDirectEntity() is HydraMortar ? MortarRangeSqr : DamageRangeSqr);
    }

    private void Behead(HydraHead head)
    {
        head.SwitchTo(HeadState.Dying);
        head.ScheduleRespawn();
        _tactics.PickDeadHead()?.ScheduleRespawn();
    }

    private void LoseHeads(int time)
    {
        if (time == 1)
            foreach (HydraHead head in _heads)
            {
                head.CancelRespawn();
                if (!head.IsDead)
                    head.SwitchTo(HeadState.Idle);
            }

        int dying = time / HeadDeathGap - 1;
        if (time % HeadDeathGap == 0 && dying < Heads && !_heads[dying].IsDead)
            _heads[dying].SwitchTo(HeadState.Dying);
    }

    private void LookForPlayers()
    {
        if (Random.NextFloat() >= NoticeChance)
            return;
        if (Level.GetNearestPlayer(X, Y, Z, Sight, true, double.MaxValue) is { } player)
        {
            SetTarget(player);
            _chaseTicks = ChaseTicks + Random.NextInt(ChaseSpread);
        }
        else
            _stir = (Random.NextFloat() - 0.5f) * StirSpeed;
    }

    private void Attack(LivingEntity target)
    {
        LookAt(target, HeadTurn, MaxPitch);
        foreach (HydraHead head in _heads)
            if (!head.IsAttacking && !head.IsOpportunist)
                head.Target = target;
        if (target.IsAlive() && GetSensing().CanSee(target))
            _tactics.AttackMain(target);
        if (_chaseTicks-- <= 0 || !target.IsAlive() || target.DistanceToSqr(this) > Sight * Sight)
            SetTarget(null);
    }

    private void Stir()
    {
        if (Random.NextFloat() < StirChance)
            _stir = (Random.NextFloat() - 0.5f) * StirSpeed;
        YRot += _stir;
        XRot = 0.0f;
        foreach (HydraHead head in _heads)
            if (head.IsIdle)
                head.Target = null;
    }

    private void Trample()
    {
        int turn = TickCount % SmashInterval;
        if (turn == 0)
        {
            Smash(_body.BoundingBox);
            Smash(_tail.BoundingBox);
        }

        for (int i = turn; i < Heads; i += SmashInterval)
            if (!_heads[i].IsDead)
                Smash(_heads[i].Skull.BoundingBox);
        if (TickCount % FloorInterval == 0 && !HasSteadyFloor())
            Smash(BoundingBox.Move(0.0, -1.0, 0.0));
    }

    private bool HasSteadyFloor()
    {
        AABB box = BoundingBox;
        int solid = 0;
        int total = 0;
        int y = Mth.Floor(box.MinY) - 1;
        foreach (BlockPos pos in BlockBox.Each(new BlockPos(box.MinX, y, box.MinZ),
                     new BlockPos(box.MaxX, y, box.MaxZ)))
        {
            ++total;
            if (Level.GetBlockState(pos).GetMaterial().IsSolid())
                ++solid;
        }

        return solid >= total * SteadyFloor;
    }

    private void DragBehind(HydraPart part, double reach)
    {
        float yaw = YBodyRot * Mth.DegToRad;
        part.SetPos(X + Mth.Sin(yaw) * reach, Y + 0.1, Z - Mth.Cos(yaw) * reach);
    }

    private void Shove(HydraPart part)
    {
        _touched.Clear();
        Level.GetEntities(this, part.BoundingBox, null, _touched);
        foreach (Entity entity in _touched)
        {
            if (entity is not LivingEntity || entity is Player { Abilities.Instabuild: true })
                continue;
            double x = entity.X - part.X;
            double z = entity.Z - part.Z;
            double distanceSqr = Math.Max(x * x + z * z, 0.1);
            entity.Push(x / distanceSqr * ShoveForce, ShoveLift, z / distanceSqr * ShoveForce);
        }
    }
}
