using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Ice;

public sealed class UnstableIceCore : IceMonster
{
    internal const int FuseTicks = 60;
    private const int LastDeathTick = 19;
    private const double Health = 20.0;
    private const double Pace = 0.23;
    private const double Attack = 3.0;
    private const float Eyes = 1.35f;
    private const int Group = 2;
    private const float BlastRadius = 1.0f;

    public UnstableIceCore(Level level) : base(level)
    {
    }

    internal override MobKind Kind => IceMonsters.UnstableCore;

    public override void RegisterGoals() => AddCommonGoals(new MeleeAttackGoal(this, 1.0, false));

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
    }

    public override float GetEyeHeight() => Eyes;

    public override int GetMaxSpawnClusterSize() => Group;

    public override void TickDeath()
    {
        if (++DeathTime < FuseTicks)
            return;
        if (!Level.IsClientSide)
            Explode();
        DeathTime = LastDeathTick;
        base.TickDeath();
        DeathTime = FuseTicks;
    }

    private void Explode()
    {
        bool breaksBlocks = Griefing.IsAllowed(Level);
        Level.Explode(this, X, Y, Z, BlastRadius, false, breaksBlocks, false, false, false, -1.0f);
        if (breaksBlocks)
            StainedBlast.Stain(Level, new BlockPos(this), Random);
    }
}
