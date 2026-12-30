using ArcTwilightForest.Gear;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class RedcapSapper : Redcap
{
    private const double Health = 30.0;
    private const double Toughness = 2.0;
    private const int Supply = 3;

    public RedcapSapper(Level level) : base(level) => Tnt = Supply;

    internal override MobKind Kind => TwilightMonsters.RedcapSapper;

    private protected override Item PickItem => TwilightGear.IronwoodPickaxe;

    private protected override Item BootItem => TwilightGear.IronwoodBoots;

    public override void RegisterGoals()
    {
        base.RegisterGoals();
        GoalSelector.AddGoal(4, new RedcapPlantTntGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.Armor).SetBaseValue(Toughness);
    }
}
