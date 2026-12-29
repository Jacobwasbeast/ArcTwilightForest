using System;
using System.Collections.Generic;
using Arc.Api.Util;
using ArcTwilightForest.Mobs.Bosses.DarkTower;
using ArcTwilightForest.Mobs.Monsters.Tower;
using ArcTwilightForest.Tower;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs.Monsters;

namespace ArcTwilightForest.GhastTrap;

public sealed class GhastTrapBlockEntity : BlockEntity, ITickable
{
    private const int FullCharge = 3;
    private const int ActiveTicks = 120;
    private const double SearchWidth = 10.0;
    private const double SearchHeight = 16.0;
    private const double PullWidth = 6.0;
    private const double Pull = -0.1;
    private const double PullHeight = 1.5;
    private const double BossPullHeight = 2.5;
    private const int HurtChance = 10;
    private const float Damage = 10.0f;

    private readonly List<CarminiteGhastling> _caught = new();
    private int _ticks;
    private bool _wasActive;

    internal bool IsCharged => _caught.Count >= FullCharge;

    private AABB PullBox => AABB.NewPermanent(Pos.X + 0.5 - PullWidth, Pos.Y + 0.5, Pos.Z + 0.5 - PullWidth,
        Pos.X + 1.5 + PullWidth, Pos.Y + 1.5 + SearchHeight * 2.0, Pos.Z + 1.5 + PullWidth);

    public override ulong GetType() => TwilightTraps.GhastTrapType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new GhastTrapBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is not GhastTrapBlock)
            return;
        bool isActive = state.GetValue(VanishingBlock.Active);
        if (isActive != _wasActive)
        {
            _wasActive = isActive;
            _ticks = 0;
            _caught.Clear();
        }

        ++_ticks;
        if (!isActive)
            Listen();
        else if (Level.IsClientSide)
            TrapEffects.Spin(Level, Pos, _ticks);
        else
            Work(state);
    }

    private void Listen()
    {
        CarminiteGhastling watched = null;
        int seen = 0;
        AABB box = AABB.NewTemp(Pos.X, Pos.Y, Pos.Z, Pos.X + 1, Pos.Y + 1, Pos.Z + 1)
            .Grow(SearchWidth, SearchHeight, SearchWidth);
        foreach (Entity entity in Level.GetEntitiesOfClass(typeof(CarminiteGhastling), box))
        {
            var ghastling = (CarminiteGhastling)entity;
            if (Level.Random.NextInt(++seen) == 0)
                watched = ghastling;
            if (ghastling.DeathTime <= 0)
                continue;
            if (Level.IsClientSide)
                TrapEffects.Draw(Level, Pos, ghastling);
            if (!_caught.Contains(ghastling))
                _caught.Add(ghastling);
        }

        if (Level.IsClientSide)
            TrapEffects.Hum(Level, Pos, _ticks, Math.Min(FullCharge, _caught.Count), watched);
    }

    private void Work(BlockState state)
    {
        foreach (Entity entity in Level.GetEntitiesOfClass(typeof(Ghast), PullBox))
        {
            entity.Xd = (entity.X - Pos.X - 0.5) * Pull;
            entity.Yd = (entity.Y - Pos.Y - PullHeight) * Pull;
            entity.Zd = (entity.Z - Pos.Z - 0.5) * Pull;
            if (Level.Random.NextInt(HurtChance) == 0)
                entity.Hurt(DamageSource.Generic, Damage);
        }

        foreach (Entity entity in Level.GetEntitiesOfClass(typeof(UrGhast), PullBox))
            ((UrGhast)entity).Reel((entity.X - Pos.X - 0.5) * Pull, (entity.Y - Pos.Y - BossPullHeight) * Pull,
                (entity.Z - Pos.Z - 0.5) * Pull);

        if (_ticks >= ActiveTicks)
            Level.SetBlockAndUpdate(Pos, state.SetValue(VanishingBlock.Active, false));
    }
}
