using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Mobs.Monsters;

internal sealed class GuardBreadGoal : AvoidEntityGoal
{
    private readonly Kobold _kobold;

    internal GuardBreadGoal(Kobold kobold, float range, double speed) : base(kobold, typeof(Player), range, speed,
        speed) => _kobold = kobold;

    public override string GetName() => "GuardBread";

    public override bool CanUse() => _kobold.HasBread && base.CanUse();
}
