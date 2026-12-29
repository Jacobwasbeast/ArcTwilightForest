using ConsolesForever.Blocks;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Bosses;

public sealed class PlateauBoss : ForestBoss
{
    private const double Health = 20.0;
    private const double Pace = 0.7;
    private const double Attack = 2.0;
    private const int Experience = 647;
    private const int Territory = 30;

    public PlateauBoss(Level level) : base(level) => ExperienceReward = Experience;

    internal override BossKind Boss => TwilightBosses.PlateauBoss;

    internal static void DefineData(ulong type) => DefineHome(type);

    public override void RegisterGoals()
    {
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
    }

    private protected override HomeArea MakeHome() => new(Territory);

    protected override Block PickChest() => TwilightRegistry.FindBlock("canopy_chest");
}
