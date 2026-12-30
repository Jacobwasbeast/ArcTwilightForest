using System;
using System.Collections.Generic;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs.Bosses;
using ConsolesForever.Entities.Players;
using ConsolesForever.GameRules;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcTwilightForest.Mobs.Bosses;

public abstract class ForestBoss : ForestMonster, IHomebound
{
    protected const double HomePace = 1.25;
    private const int VanishTicks = 20;
    private const byte VanishEvent = 60;
    private const int Clouds = 20;
    private const double CloudDrift = 0.02;
    private const int LavaReach = 9;

    private static EntityDataAccessor<CompoundTag> s_home;

    private readonly BossSpoils _spoils = new();
    private readonly HashSet<string> _fighters = new();
    private readonly ServerBossEvent _bar;
    private HomeArea _home;

    protected ForestBoss(Level level) : base(level)
    {
        if (!level.IsClientSide)
            _bar = new ServerBossEvent(Boss.NameKey, "", BarTint, BarOverlay);
    }

    internal abstract BossKind Boss { get; }

    internal bool WasFoughtBy(Player player) => _fighters.Contains(player.GetUUID());

    internal override MobKind Kind => Boss.Mob;

    internal HomeArea Home => _home ??= MakeHome();

    HomeArea IHomebound.Home => Home;

    internal BlockPos ChestSpot => Home.IsIn(Level) ? Home.Center.Value.Below() : new BlockPos(this);

    protected virtual bool HasBar => true;

    private protected virtual BossBarColor BarTint => Boss.Tint;

    protected virtual BossBarOverlay BarOverlay => BossBarOverlay.Progress;

    protected virtual bool LeavesSpoils => Level.GetGameRules().GetBoolean((int)GameRulesRule.Domobloot);

    protected virtual bool LeavesSpawner => true;

    protected virtual bool IsDeathOver => DeathTime >= VanishTicks;

    private protected static void DefineHome(ulong type) =>
        s_home = SynchedEntityData.DefineId(type, GameEntityType.Monster, EntityDataSerializers.CompoundTag);

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_home, new CompoundTag());
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (Level.IsClientSide && accessor.Id == s_home.Id)
            Home.Load(EntityData.Get(s_home));
    }

    public override void StartSeenByPlayer(Player player)
    {
        base.StartSeenByPlayer(player);
        if (HasBar)
            _bar.AddPlayer(player, 0);
    }

    public override void StopSeenByPlayer(Player player)
    {
        base.StopSeenByPlayer(player);
        _bar.RemovePlayer(player);
    }

    public override void SetCustomName(string customName, string ownerUUID, bool namedByRestrictedPlayer)
    {
        base.SetCustomName(customName, ownerUUID, namedByRestrictedPlayer);
        _bar?.SetName(customName);
    }

    public override void Tick()
    {
        if (!Level.IsClientSide && Level.GetDifficulty() == Difficulty.Peaceful)
        {
            RestoreSpawner();
            Leave();
            Remove();
            return;
        }

        if (Level.IsClientSide)
            FarSight.IsOpen = true;
        base.Tick();
        if (Level.IsClientSide)
            FarSight.IsOpen = false;
    }

    public override void CustomServerAiStep()
    {
        base.CustomServerAiStep();
        _bar.SetPercent(GetBarShare());
    }

    public override void DropAllDeathLoot(bool hitByPlayer, int lootingLevel, DamageSource source)
    {
        _bar.SetPercent(0.0f);
        DropExperience(hitByPlayer);
        Player killer = hitByPlayer ? LastHurtByPlayer : null;
        AddSpoils(GetDefaultLootTable(), source, killer);
        Finish(source, killer);
    }

    public override void TickDeath()
    {
        ++DeathTime;
        if (Level.IsClientSide)
        {
            ShowDeath();
            return;
        }

        if (!IsDeathOver)
        {
            _bar.SetPercent(GetBarShare());
            return;
        }

        Level.BroadcastEntityEvent(this, VanishEvent, 0);
        if (LeavesSpoils)
            _spoils.Deposit(this, ChestSpot, PickChest());
        Leave();
        Remove();
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event == VanishEvent)
            Vanish();
        else
            base.HandleEntityEvent(@event, data);
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        if (!base.Hurt(source, damage))
            return false;
        if (!Level.IsClientSide && source.GetEntity() is Player fighter)
            _fighters.Add(fighter.GetUUID());
        if (source == DamageSource.Lava && !Level.IsClientSide)
            DrainLava();
        return true;
    }

    public override bool RemoveWhenFarAway() => false;

    public override bool ShouldDespawnInPeaceful() => false;

    public override bool CanRide(Entity vehicle) => false;

    public override bool IsPushedByWater() => false;

    public override bool CanChangeDimensions() => false;

    public override float GetWaterSlowDown() => 1.0f;

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        Home.Save(tag);
        _spoils.Save(tag);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        Home.Load(tag);
        _spoils.Load(tag);
        ShareHome();
    }

    internal void Settle(BlockPos pos)
    {
        Home.Set(Level, pos);
        ShareHome();
    }

    private protected abstract HomeArea MakeHome();

    protected abstract Block PickChest();

    protected virtual void Finish(DamageSource source, Player killer) =>
        LandmarkConquests.Conquer(Level, Home, Boss.Lair);

    protected void AddSpoils(ResourceLocation table, DamageSource source, Player killer) =>
        _spoils.Collect(this, table, source, killer);

    protected void Bequeath(ForestBoss heir) => _spoils.MoveTo(this, heir._spoils);

    protected void ShowBar(double range)
    {
        foreach (Player player in Level.Players)
            if (player.DistanceToSqr(this) <= range * range)
                _bar.AddPlayer(player, 0);
    }

    protected void HideBar() => _bar.RemoveAllPlayers();

    protected virtual void ShowDeath()
    {
    }

    protected virtual void Vanish() => Puff(X, Y, Z, ParticleType.ParticleExplode);

    protected virtual void Leave()
    {
    }

    protected virtual float GetBarShare() => GetHealth() / GetMaxHealth();

    protected void RefreshBarStyle()
    {
        _bar.SetColor(BarTint);
        _bar.SetOverlay(BarOverlay);
    }

    internal void Puff(double x, double y, double z, ParticleType cloud)
    {
        for (int i = 0; i < Clouds; ++i)
            Level.AddParticle(cloud, x + (Random.NextFloat() * 2.0f - 1.0f) * BbWidth,
                y + Random.NextFloat() * BbHeight, z + (Random.NextFloat() * 2.0f - 1.0f) * BbWidth,
                Random.NextGaussian() * CloudDrift, Random.NextGaussian() * CloudDrift,
                Random.NextGaussian() * CloudDrift, Array.Empty<int>());
    }

    internal void Smash(AABB box)
    {
        if (!Griefing.IsAllowed(Level))
            return;
        foreach (BlockPos pos in BlockBox.Each(new BlockPos(box.MinX, box.MinY, box.MinZ),
                     new BlockPos(box.MaxX, box.MaxY, box.MaxZ)))
            if (Griefing.CanBreak(Level, pos, Level.GetBlockState(pos)))
                Level.DestroyBlock(pos, false);
    }

    private void RestoreSpawner()
    {
        if (LeavesSpawner && Home.IsIn(Level) && Level.HasChunkAt(Home.Center.Value))
            Level.SetBlockAndUpdate(Home.Center.Value, Boss.Spawner.DefaultBlockState);
    }

    private void ShareHome()
    {
        var tag = new CompoundTag();
        Home.Save(tag);
        EntityData.Set(s_home, tag, true);
    }

    private void DropExperience(bool hitByPlayer)
    {
        if (!hitByPlayer)
            return;
        for (int reward = GetExperienceReward(LastHurtByPlayer); reward > 0;)
        {
            int value = ExperienceOrb.GetExperienceValue(reward);
            reward -= value;
            Level.AddEntity(new ExperienceOrb(Level, X, Y, Z, value));
        }
    }

    private void DrainLava()
    {
        AABB box = BoundingBox.Grow(LavaReach, LavaReach, LavaReach);
        foreach (BlockPos pos in BlockBox.Each(new BlockPos(box.MinX, box.MinY, box.MinZ),
                     new BlockPos(box.MaxX, box.MaxY, box.MaxZ)))
            if (Level.GetBlockState(pos).GetMaterial() == Material.Lava)
                Level.RemoveBlock(pos);
    }
}
