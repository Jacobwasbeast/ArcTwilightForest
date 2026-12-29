using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Tower;

public sealed class TowerwoodBorer : ForestArthropod
{
    private const double Health = 15.0;
    private const double Pace = 0.27;
    private const double Attack = 5.0;
    private const double Sight = 8.0;
    private const float Eyes = 0.1f;

    private readonly WakeBorersGoal _wakeGoal;

    public TowerwoodBorer(Level level) : base(level)
    {
        _wakeGoal = new WakeBorersGoal(this);
        GoalSelector.AddGoal(3, _wakeGoal, true);
    }

    internal override MobKind Kind => TowerMonsters.Borer;

    internal static void Emerge(Level level, BlockPos pos)
    {
        var borer = new TowerwoodBorer(level);
        borer.MoveTo(pos.X + 0.5, pos.Y, pos.Z + 0.5, 0.0f, 0.0f);
        level.AddEntity(borer);
        borer.SpawnAnim();
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(1, new FloatGoal(this), true);
        GoalSelector.AddGoal(4, new MeleeAttackGoal(this, 1.0, false), true);
        GoalSelector.AddGoal(5, new HideInTowerwoodGoal(this), true);
        TargetSelector.AddGoal(1, new HurtByTargetGoal(this, true, Array.Empty<ulong>()), true);
        TargetSelector.AddGoal(2, new NearestAttackableTargetGoal(this, typeof(Player), true, false, false), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
    }

    public override float GetEyeHeight() => Eyes;

    public override double GetRidingHeight() => Eyes;

    public override bool Hurt(DamageSource source, float damage)
    {
        if (!IsInvulnerableTo(source) && (source.GetEntity() != null || source == DamageSource.Magic))
            _wakeGoal.Alarm();
        return base.Hurt(source, damage);
    }

    public override void Tick()
    {
        YBodyRot = YRot;
        base.Tick();
    }

    public override void SetYBodyRot(float rotation)
    {
        YRot = rotation;
        base.SetYBodyRot(rotation);
    }
}
