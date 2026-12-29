using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Mobs.Mounts;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class Yeti : ForestMonster, IHostileMount
{
    private const string AngryTag = "Angry";
    private const double Health = 20.0;
    private const double Pace = 0.38;
    private const double Sight = 4.0;
    private const double AngrySight = 8.0;
    private const float HeadTurn = 100.0f;
    private const int DarkestSky = 32;

    private static readonly AttributeBoost s_anger = new(SharedMonsterAttributes.FollowRange, "anger_follow_boost",
        AngrySight, AttributeBoost.Add);

    private static EntityDataAccessor<bool> s_angry;

    public Yeti(Level level) : base(level)
    {
    }

    float IHostileMount.SeatHeight => BbHeight;

    float IHostileMount.SeatReach => 0.4f;

    internal override MobKind Kind => LairMonsters.Yeti;

    internal bool IsAngry => EntityData.Get(s_angry);

    internal static void DefineData(ulong type) =>
        s_angry = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new ThrowRiderGoal(this, 1.0, LairMonsters.YetiGrab, LairMonsters.YetiThrow), true);
        CommonGoals.AddIdling(this, 2, 3);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, 0.0);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_angry, false);
    }

    public override void AiStep()
    {
        base.AiStep();
        if (HostileGrip.GetVictim(this) is { } victim)
            GetLookControl().SetLookAt(victim, HeadTurn, HeadTurn);
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        if (!Level.IsClientSide && source.GetEntity() is { } attacker &&
            attacker is not Player { Abilities.Instabuild: true })
            SetAngry(true);
        return base.Hurt(source, damage);
    }

    public override void PositionRider(Entity passenger) => HostileGrip.Seat(this, passenger);

    public override bool IsDarkEnoughToSpawn()
    {
        var pos = new BlockPos(this);
        return Level.GetBiome(pos) is TwilightBiome { Kind: ForestBiome.SnowyForest } ||
               (Level.GetBrightness(LightLayerVariety.Sky, pos) <= Random.NextInt(DarkestSky) &&
                Level.GetRawBrightness(pos) <= Random.NextInt(SpawnRules.NightLight));
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean(AngryTag, IsAngry);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        SetAngry(tag.GetBoolean(AngryTag));
    }

    private void SetAngry(bool isAngry)
    {
        EntityData.Set(s_angry, isAngry, true);
        s_anger.Set(this, isAngry);
    }
}
