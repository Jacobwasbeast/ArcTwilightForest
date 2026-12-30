using ConsolesForever.Core;
using ConsolesForever.Entities.Ai;
using ConsolesForever.Entities.Ai.Goals.Movement;

namespace ArcTwilightForest.Mobs.Bosses.Snake;

internal sealed class NagaRoamGoal : RandomStrollGoal
{
    private const int Reach = 30;
    private const int Climb = 7;

    private readonly Naga _naga;

    internal NagaRoamGoal(Naga naga) : base(naga, 1.0, 1) => _naga = naga;

    public override bool CanUse() => _naga.GetTarget() == null && _naga.Home.Contains(_naga) && base.CanUse();

    public override Vec3 GetPosition() => RandomPos.GetPos(_naga, Reach, Climb);
}
