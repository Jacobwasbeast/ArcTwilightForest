using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Mobs.Bosses.Snake;

internal sealed class NagaHuntGoal : NearestAttackableTargetGoal
{
    private readonly Naga _naga;

    internal NagaHuntGoal(Naga naga) : base(naga, typeof(Player), false, false, false) => _naga = naga;

    public override bool CanUse() => base.CanUse() && _naga.IsHomeWith(_naga.GetTarget());
}
