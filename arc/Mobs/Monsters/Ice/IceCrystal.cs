using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Ice;

public sealed class IceCrystal : IceMonster
{
    private const double Health = 10.0;
    private const double Pace = 0.23;
    private const double Attack = 5.0;
    private const int Group = 4;

    private int _lifetime = -1;

    public IceCrystal(Level level) : base(level)
    {
    }

    internal override MobKind Kind => IceMonsters.IceCrystal;

    public override void RegisterGoals() => AddCommonGoals(new MeleeAttackGoal(this, 1.0, false));

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
    }

    public override void AiStep()
    {
        base.AiStep();
        if (!Level.IsClientSide && _lifetime > 0 && TickCount >= _lifetime)
            Remove();
    }

    public override int GetMaxSpawnClusterSize() => Group;

    internal void LiveFor(int ticks) => _lifetime = ticks;
}
