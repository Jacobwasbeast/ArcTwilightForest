using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Mobs.Monsters;

internal sealed class HungryTargetGoal : NearestAttackableTargetGoal
{
    private readonly Kobold _kobold;

    internal HungryTargetGoal(Kobold kobold) : base(kobold, typeof(Player), true, false, false) => _kobold = kobold;

    public override string GetName() => "HungryTarget";

    public override bool CanUse() => !_kobold.HasBread && base.CanUse();
}
