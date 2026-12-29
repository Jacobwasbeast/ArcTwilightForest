using ArcTwilightForest.Combat;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.Labyrinth;

internal sealed class GroundSlamGoal : Goal
{
    private const double NearestSqr = 2.0;
    private const double FarthestSqr = 9.0;
    private const int SeenChance = 48;
    private const int UnseenChance = 40;
    private const int ShortestRest = 400;
    private const int RestSpread = 400;
    private const int ShortestWindup = 60;
    private const int WindupSpread = 60;
    private const float HeadTurn = 30.0f;
    private const double Reach = 7.5;
    private const double Height = 3.0;
    private const double Lift = 0.23;
    private const float DamageShare = 0.5f;
    private const float Volume = 2.0f;
    private const int DustCount = 80;
    private const float DustReach = 5.0f;

    private readonly Minoshroom _mob;
    private LivingEntity _target;
    private int _restedAt;
    private int _left;

    internal GroundSlamGoal(Minoshroom mob)
    {
        _mob = mob;
        SetRequiredControlFlags(1 | 2);
    }

    internal static void ShowDust(Minoshroom mob)
    {
        Random random = mob.GetRandom();
        var pos = new BlockPos(mob);
        int[] floor = { Block.GetStateId(mob.Level.GetBlockState(pos.Below())) };
        for (int i = 0; i < DustCount; ++i)
            mob.Level.AddParticle(ParticleType.ParticleBlockCrack,
                pos.X + (random.NextFloat() * 2.0f - 1.0f) * DustReach,
                mob.BoundingBox.MinY + 0.1 + random.NextFloat() * 0.3f,
                pos.Z + (random.NextFloat() * 2.0f - 1.0f) * DustReach, 0.0, 0.0, 0.0, floor);
    }

    public override string GetName() => "GroundSlam";

    public override bool CanUse()
    {
        _target = _mob.GetTarget();
        return _target != null && _mob.TickCount >= _restedAt && _mob.OnGround &&
               _mob.DistanceToSqr(_target) is >= NearestSqr and <= FarthestSqr &&
               _mob.GetRandom().NextInt(_mob.CanSee(_target) ? SeenChance : UnseenChance) == 0;
    }

    public override bool CanContinueToUse() => _left > 0;

    public override void Start()
    {
        _restedAt = _mob.TickCount + ShortestRest + _mob.GetRandom().NextInt(RestSpread);
        _left = ShortestWindup + _mob.GetRandom().NextInt(WindupSpread);
        _mob.SlamWindup = _left;
        _mob.GetNavigation().Stop();
    }

    public override void Stop()
    {
        _left = 0;
        _target = null;
        _mob.SlamWindup = 0;
    }

    public override void Tick()
    {
        _mob.GetLookControl().SetLookAt(_target, HeadTurn, HeadTurn);
        _mob.GetMoveControl().Operation = MoveControlOperation.Wait;
        if (--_left <= 0)
            Slam();
    }

    private void Slam()
    {
        _mob.SlamWindup = 0;
        _mob.PlaySound(Minoshroom.SlamSound, Volume, 1.0f + _mob.GetRandom().NextFloat() * 0.1f);
        float damage = (float)_mob.GetAttribute(SharedMonsterAttributes.AttackDamage).GetValue() * DamageShare;
        var pos = new BlockPos(_mob);
        AABB box = AABB.NewTemp(pos.X - Reach, pos.Y, pos.Z - Reach, pos.X + Reach, pos.Y + Height, pos.Z + Reach);
        foreach (Entity entity in _mob.Level.GetEntitiesOfClass(typeof(Player), box))
        {
            if (!entity.OnGround)
                continue;
            entity.Push(0.0, Lift, 0.0);
            entity.HurtMarked = true;
            entity.Hurt(ForestStrike.Slam(_mob), damage);
        }
    }
}
