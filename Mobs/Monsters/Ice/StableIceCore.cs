using ArcTwilightForest.Projectiles;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Ice;

public sealed class StableIceCore : IceMonster, IRangedAttackMob
{
    private const double Health = 20.0;
    private const double Pace = 0.23;
    private const double Attack = 3.0;
    private const double ShotPace = 1.25;
    private const int ShotInterval = 20;
    private const float ShotRange = 10.0f;
    private const double ShotDrop = 1.4;
    private const float ShotSpeed = 1.6f;
    private const float ShotSpread = 6.0f;
    private const float Eyes = 1.35f;
    private const int Group = 2;

    public StableIceCore(Level level) : base(level)
    {
    }

    internal override MobKind Kind => IceMonsters.StableCore;

    public override void RegisterGoals() =>
        AddCommonGoals(new RangedAttackGoal(this, this, ShotPace, ShotInterval, ShotRange));

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
    }

    public override float GetEyeHeight() => Eyes;

    public override int GetMaxSpawnClusterSize() => Group;

    public void PerformRangedAttack(LivingEntity target, float distanceFactor)
    {
        var snowball = new IceSnowball(Level, this);
        snowball.SetPos(X, Y + Eyes, Z);
        snowball.LobAt(target, ShotDrop, ShotSpeed, ShotSpread);
        PlaySound(IceMonsters.CoreShoot, 1.0f, 1.0f / (Random.NextFloat() * 0.4f + 0.8f));
        Level.AddEntity(snowball);
    }
}
