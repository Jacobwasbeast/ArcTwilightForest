using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Mobs.Mounts;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters.Goblins;

public sealed class LowerGoblinKnight : GoblinKnight
{
    private const double Health = 20.0;
    private const double Pace = 0.28;
    private const double Attack = 4.0;
    private const double Armour = 17.0;
    private const double Shoulders = 0.91;

    private static readonly AttributeBoost s_armourBoost =
        new(SharedMonsterAttributes.Armor, "armor_boost", Armour, AttributeBoost.Add);

    private static EntityDataAccessor<bool> s_armour;

    public LowerGoblinKnight(Level level) : base(level)
    {
    }

    internal override MobKind Kind => LairMonsters.LowerGoblinKnight;

    internal UpperGoblinKnight Partner => HostileGrip.GetVictim(this) as UpperGoblinKnight;

    private protected override EntityDataAccessor<bool> ArmourData => s_armour;

    private protected override AttributeBoost ArmourBoost => s_armourBoost;

    private MobVoice Voice => HasArmour ? LairMonsters.MuffledKnightVoice : Kind.Voice;

    internal static void DefineData(ulong type) =>
        s_armour = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new HoldStillGoal(this), true);
        GoalSelector.AddGoal(1, new FloatGoal(this), true);
        GoalSelector.AddGoal(3, new KnightMeleeGoal(this, () => Partner is { IsSpearing: true }), true);
        CommonGoals.AddIdling(this, 6, 7);
        CommonGoals.AddHunting(this, false);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data, string name)
    {
        data = base.FinalizeMobSpawn(difficulty, data, name);
        var partner = new UpperGoblinKnight(Level);
        partner.MoveTo(X, Y + 1.0, Z, YRot, 0.0f);
        partner.FinalizeMobSpawn(difficulty, null, "");
        Level.AddEntity(partner);
        partner.StartRiding(this, true);
        return data;
    }

    public override double GetRideHeight() => BbHeight * Shoulders;

    public override void PositionRider(Entity passenger)
    {
        base.PositionRider(passenger);
        if (passenger is not UpperGoblinKnight knight)
            return;
        knight.YBodyRot = YRot;
        knight.YHeadRot = YRot;
        knight.YRot = YRot;
    }

    public override bool DoHurtTarget(Entity target) =>
        HostileGrip.GetVictim(this) is LivingEntity rider
            ? rider.DoHurtTarget(target)
            : base.DoHurtTarget(target);

    public override bool Hurt(DamageSource source, float damage)
    {
        if (!Level.IsClientSide && source.GetEntity() is { } attacker)
        {
            if (IsHitInFront(attacker) && Partner is { HasShield: true } partner &&
                partner.TakeHitOnShield(source, damage))
                return false;
            ExposeBack(attacker);
        }

        return base.Hurt(source, damage);
    }

    public override SoundEvent GetAmbientSound() => Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => Voice.Hurt;

    public override SoundEvent GetDeathSound() => Voice.Death;
}
