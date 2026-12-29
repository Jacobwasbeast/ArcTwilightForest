using System;
using System.Collections.Generic;
using ArcTwilightForest.Scepters;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

internal sealed class LichServants
{
    private const int MostActive = 3;
    private const int Total = 9;
    private const int BabyShare = 4;
    private const int BabyOdds = 5;
    private const double Reach = 32.0;
    private const double Climb = 16.0;
    private const float ShadeSpread = 0.0625f;
    private const float Shade = 0.125f;

    private readonly Lich _lich;
    private readonly List<LichMinion> _all = new();
    private int _babies;

    internal LichServants(Lich lich) => _lich = lich;

    internal int Left { get; private set; } = Total;

    internal bool IsSpent => Left <= 0 && All.Count == 0;

    internal List<LichMinion> All
    {
        get
        {
            _all.RemoveAll(minion => !minion.IsAlive() || !IsNear(minion));
            return _all;
        }
    }

    internal void Summon()
    {
        if (Left <= 0 || All.Count >= MostActive)
            return;
        --Left;
        LivingEntity target = _lich.GetTarget();
        if (_lich.Leap.FindSpot(target) is not { } spot)
            return;
        var minion = new LichMinion(_lich.Level) { Master = _lich };
        minion.SetPos(spot.X, spot.Y, spot.Z);
        DifficultyInstance difficulty = _lich.Level.GetCurrentDifficultyAt(new BlockPos(minion));
        minion.FinalizeMobSpawn(difficulty, new ZombieGroupData(PickBaby(), false, false), "");
        if (!_lich.Level.AddEntity(minion))
            return;
        _all.Add(minion);
        minion.SetTarget(target);
        minion.SpawnAnim();
        Random random = _lich.GetRandom();
        minion.PlaySound(TwilightLich.MinionSummon, 1.0f,
            ((random.NextFloat() - random.NextFloat()) * 0.7f + 1.0f) * 0.75f);
        _lich.Swing(InteractionHand.MainHand);
        MagicTrail.Send(_lich, _lich, minion, MagicDust.Pack(random.NextFloat() * ShadeSpread + Shade,
            random.NextFloat() * ShadeSpread + Shade, random.NextFloat() * ShadeSpread + Shade));
    }

    internal static Lich FindMaster(LichMinion minion)
    {
        foreach (Entity entity in minion.Level.GetEntitiesOfClass(typeof(Lich),
                     minion.BoundingBox.Grow(Reach, Climb, Reach)))
            if (entity is Lich { IsShadow: false } lich && lich.IsAlive() && lich.Servants.TryAdopt(minion))
                return lich;
        return null;
    }

    internal void Save(CompoundTag tag)
    {
        tag.PutInt("MinionsToSummon", Left);
        tag.PutInt("BabyMinionsSummoned", _babies);
    }

    internal void Load(CompoundTag tag)
    {
        if (tag.Contains("MinionsToSummon"))
            Left = tag.GetInt("MinionsToSummon");
        _babies = tag.GetInt("BabyMinionsSummoned");
    }

    private bool TryAdopt(LichMinion minion)
    {
        if (All.Count >= MostActive)
            return false;
        _all.Add(minion);
        MagicTrail.Send(_lich, minion, _lich, 0);
        minion.SetTarget(_lich.GetTarget());
        return true;
    }

    private bool IsNear(LichMinion minion) =>
        Math.Abs(minion.X - _lich.X) <= Reach && Math.Abs(minion.Z - _lich.Z) <= Reach &&
        Math.Abs(minion.Y - _lich.Y) <= Climb;

    private bool PickBaby()
    {
        if (_lich.Level.GetDifficulty() != Difficulty.Hard || _babies >= Total / BabyShare ||
            _lich.GetRandom().NextInt(BabyOdds) != 0)
            return false;
        ++_babies;
        return true;
    }
}
