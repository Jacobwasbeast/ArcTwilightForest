using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Selectors;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

internal sealed class HydraTactics
{
    private const int BitingHeads = 3;
    private const int BiteWeight = 2;
    private const int BiteChance = 10;
    private const int FlameChance = 100;
    private const int MortarChance = 160;
    private const int SideFlameChance = 2;
    private const int SideMortarChance = 3;
    private const int SideInterval = 5;
    private const double SideRange = 20.0;
    private const float NearestBite = 4.0f;
    private const float FarthestBite = 10.0f;
    private const float FlameRange = 20.0f;
    private const float NearestMortar = 8.0f;
    private const float FarthestMortar = 32.0f;
    private const float Activity = 0.3f;
    private const float HardActivity = 0.5f;

    private readonly Hydra _hydra;
    private readonly HydraHead[] _heads;

    internal HydraTactics(Hydra hydra, HydraHead[] heads)
    {
        _hydra = hydra;
        _heads = heads;
    }

    internal void AttackMain(Entity target)
    {
        float distance = target.DistanceTo(_hydra);
        bool isAbove = target.BoundingBox.MinY > _hydra.BoundingBox.MaxY;
        foreach (HydraHead head in _heads)
        {
            if (!head.IsIdle || IsBusy(head))
                continue;
            if (head.Number < BitingHeads && distance is > NearestBite and < FarthestBite && Roll(BiteChance) &&
                CountActive() > BiteWeight && !IsAnyBiting(head))
                head.Begin(HeadState.BiteBeginning);
            else if (distance is > 0.0f and < FlameRange && Roll(FlameChance))
                head.Begin(HeadState.FlameBeginning);
            else if (distance is > NearestMortar and < FarthestMortar && !isAbove && Roll(MortarChance))
                head.Begin(HeadState.MortarBeginning);
        }
    }

    internal void AttackBystanders()
    {
        if (_hydra.TickCount % SideInterval != 0 || FindBystander() is not { } bystander)
            return;
        float distance = bystander.DistanceTo(_hydra);
        for (int i = 1; i < _heads.Length; ++i)
        {
            HydraHead head = _heads[i];
            if (!head.IsIdle || !IsOnThisSide(head, bystander))
                continue;
            if (distance is > 0.0f and < FlameRange && Roll(SideFlameChance))
                Surprise(head, bystander, HeadState.FlameBeginning);
            else if (distance is > NearestMortar and < FarthestMortar && Roll(SideMortarChance))
                Surprise(head, bystander, HeadState.MortarBeginning);
        }
    }

    internal HydraHead PickDeadHead()
    {
        int count = 0;
        HydraHead picked = null;
        foreach (HydraHead head in _heads)
            if (head.CanRespawn && _hydra.GetRandom().NextInt(++count) == 0)
                picked = head;
        return picked;
    }

    private static void Surprise(HydraHead head, Entity target, HeadState attack)
    {
        head.Target = target;
        head.IsOpportunist = true;
        head.Begin(attack);
    }

    private bool Roll(int chance) => _hydra.GetRandom().NextInt(chance) == 0;

    private bool IsBusy(HydraHead tested)
    {
        int attacks = 0;
        foreach (HydraHead head in _heads)
            if (head != tested && head.IsAttacking)
                attacks += head.IsBiting ? 1 + BiteWeight : 1;
        float activity = _hydra.Level.GetDifficulty() == Difficulty.Hard ? HardActivity : Activity;
        return attacks >= 1 + CountActive() * activity;
    }

    private int CountActive()
    {
        int count = 0;
        foreach (HydraHead head in _heads)
            if (!head.IsDead)
                ++count;
        return count;
    }

    private bool IsAnyBiting(HydraHead tested)
    {
        foreach (HydraHead head in _heads)
            if (head != tested && head.IsBiting)
                return true;
        return false;
    }

    private bool IsOnThisSide(HydraHead head, Entity target) =>
        GetFlatDistanceSqr(head.Skull, target) < GetFlatDistanceSqr(_hydra, target);

    private static double GetFlatDistanceSqr(Entity from, Entity to)
    {
        double x = from.X - to.X;
        double z = from.Z - to.Z;
        return x * x + z * z;
    }

    private Entity FindBystander()
    {
        Entity nearest = null;
        double nearestDistance = double.MaxValue;
        foreach (Entity entity in _hydra.Level.GetEntitiesOfClass(typeof(LivingEntity),
                     AABB.NewTemp(_hydra.X, _hydra.Y, _hydra.Z, _hydra.X + 1.0, _hydra.Y + 1.0, _hydra.Z + 1.0)
                         .Grow(SideRange, SideRange, SideRange)))
        {
            double distance = entity.DistanceToSqr(_hydra);
            if (distance >= nearestDistance || entity is Hydra || entity == _hydra.GetTarget() || IsTargeted(entity) ||
                !EntitySelector.NoCreativeOrSpectator.Apply(entity) || !_hydra.GetSensing().CanSee(entity))
                continue;
            nearest = entity;
            nearestDistance = distance;
        }

        return nearest;
    }

    private bool IsTargeted(Entity entity)
    {
        foreach (HydraHead head in _heads)
            if (head.Target == entity)
                return true;
        return false;
    }
}
