using ArcTwilightForest.Combat;
using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Mobs.Mounts;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.GameRules;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class PinchBeetle : ForestArthropod, IHostileMount
{
    private const double Health = 40.0;
    private const double Pace = 0.23;
    private const double Bite = 4.0;
    private const double Shell = 2.0;
    private const double ChargePace = 1.5;
    private const float LoadedWidth = 2.2f;
    private const float LoadedHeight = 1.6f;
    private const float HeadTurn = 100.0f;
    private const int PlankDrops = 3;
    private const int StickDrops = 2;

    private bool _isLoaded;

    public PinchBeetle(Level level) : base(level)
    {
    }

    float IHostileMount.SeatHeight => 0.425f;

    float IHostileMount.SeatReach => 0.75f;

    internal override MobKind Kind => LairMonsters.PinchBeetle;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(2, new ChargeGoal(this, ChargePace), true);
        GoalSelector.AddGoal(4, new MeleeAttackGoal(this, 1.0, false), true);
        CommonGoals.AddIdling(this, 6, 7);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Bite);
        GetAttribute(SharedMonsterAttributes.Armor).SetBaseValue(Shell);
    }

    public override void AiStep()
    {
        base.AiStep();
        Entity victim = HostileGrip.GetVictim(this);
        Resize(victim != null);
        if (victim == null)
            return;
        GetLookControl().SetLookAt(victim, HeadTurn, HeadTurn);
        if (Level.IsClientSide)
            return;
        if (victim is Player { Abilities.Invulnerable: true })
        {
            victim.StopRiding();
            SetTarget(null);
        }
        else if (victim is LivingEntity target)
            SetTarget(target);
    }

    public override void Die(DamageSource source)
    {
        EjectPassengers();
        base.Die(source);
    }

    public override void Knockback(Entity attacker, float strength, double x, double z)
    {
        if (!_isLoaded)
            base.Knockback(attacker, strength, x, z);
    }

    public override bool DoHurtTarget(Entity target)
    {
        if (HostileGrip.GetVictim(this) == null)
            HostileGrip.Snatch(this, target);
        return MobStrike.Hit(this, target, ForestStrike.Clamp(this), null);
    }

    public override void PositionRider(Entity passenger) => HostileGrip.Seat(this, passenger);

    public override bool StartRiding(Entity vehicle, bool force)
    {
        if (vehicle is not Boat boat)
            return base.StartRiding(vehicle, force);
        if (Level.IsClientSide || boat.Removed)
            return false;
        boat.Remove();
        if (Level.GetGameRules().GetBoolean((int)GameRulesRule.Doentitydrops))
        {
            Block planks = PlanksBlockVariant.FromData((int)boat.GetBoatType()).Block;
            SpawnAtLocation(new ItemInstance(planks, PlankDrops), 0.0f);
            SpawnAtLocation(GameItems.Stick, StickDrops, 0.0f);
        }

        PlaySound(SoundEvents.ZombieBreakDoorWood, 1.0f, 1.0f);
        return false;
    }

    private void Resize(bool isLoaded)
    {
        if (isLoaded == _isLoaded)
            return;
        _isLoaded = isLoaded;
        SetSize(isLoaded ? LoadedWidth : Kind.Width, isLoaded ? LoadedHeight : Kind.Height);
    }
}
