using System;
using System.Collections.Generic;
using ArcTwilightForest.Combat;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.YetiLair;

public sealed class FallingIce : FallingBlockEntity
{
    private const string HangTag = "HangTime";
    private const int DefaultHang = 100;
    private const float SafeFall = 5.0f;
    private const int MostDamage = 100;
    private const int WarningFlakes = 10;
    private const int Shards = 200;
    private const float ShatterVolume = 3.0f;
    private const float ShatterPitch = 0.5f;

    private static readonly float[] s_damagePerBlock = { 0.0f, 0.5f, 1.0f, 2.0f };

    private static EntityDataAccessor<int> s_state;

    private int _hangTime = DefaultHang;

    public FallingIce(Level level) : base(level)
    {
        BlockState = Blocks.PackedIce.DefaultBlockState;
        DropItem = false;
    }

    internal FallingIce(Level level, BlockPos pos, BlockState state, int hangTime)
        : base(level, pos.X + 0.5, pos.Y, pos.Z + 0.5, state)
    {
        _hangTime = hangTime;
        Time = 1;
        DropItem = false;
        ShareState();
    }

    internal static void DefineData()
    {
        ulong type = TwilightYeti.IceType.GetGameType();
        SynchedEntityData.DefineId(type, EntityType.Entity, EntityDataSerializers.BlockPos);
        s_state = SynchedEntityData.DefineId(type, EntityType.Entity, EntityDataSerializers.Int);
    }

    public override ulong GetType() => TwilightYeti.IceType.GetGameType();

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_state, Block.GetStateId(Blocks.PackedIce.DefaultBlockState));
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (Level.IsClientSide && accessor.Id == s_state.Id)
            BlockState = Block.StateById(EntityData.Get(s_state));
    }

    public override void Tick()
    {
        if (!Level.IsClientSide)
            SetNoGravity(Time < _hangTime);
        else if (IsNoGravity())
            ShowWarning();
        base.Tick();
    }

    public override void CauseFallDamage(float fallDistance, float damageMultiplier)
    {
        if (Level.IsClientSide)
            return;
        int blocks = Mth.Ceil(fallDistance - SafeFall);
        if (blocks >= 0)
            Crush(Math.Min(Mth.Floor(blocks * s_damagePerBlock[Level.GetDifficulty().Id]), MostDamage));
        Level.SendParticles(ParticleType.ParticleBlockCrack, false, X, Y, Z, Shards, 1.2, 2.0, 1.2, 0.0,
            new[] { Block.GetStateId(BlockState) });
        PlaySound(SoundType.Glass.BreakSound, ShatterVolume, ShatterPitch);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutInt(HangTag, _hangTime);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        _hangTime = tag.GetInt(HangTag);
        ShareState();
    }

    private void ShareState() => EntityData.Set(s_state, Block.GetStateId(BlockState), true);

    private void Crush(int damage)
    {
        var victims = new List<Entity>(Level.GetEntities(this, BoundingBox.Grow(1.0, 0.0, 1.0), null));
        foreach (Entity victim in victims)
            if (victim is not AlphaYeti)
                victim.Hurt(TwilightDamage.FallingIce, damage);
    }

    private void ShowWarning()
    {
        for (int i = 0; i < WarningFlakes; ++i)
            Level.AddParticle(ParticleType.ParticleBlockCrack, X + 1.5f * (Random.NextFloat() - Random.NextFloat()),
                Y - 4.0f * (Random.NextFloat() - Random.NextFloat()) - 3.0f,
                Z + 1.5f * (Random.NextFloat() - Random.NextFloat()), 0.0, -1.0, 0.0,
                new[] { Block.GetStateId(BlockState) });
    }
}
