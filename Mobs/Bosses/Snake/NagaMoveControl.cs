using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.Snake;

internal sealed class NagaMoveControl : MoveControl
{
    private const float SwayPace = 0.3f;
    private const float SwayWidth = 0.6f;
    private const float Settling = 0.8f;

    private readonly Naga _naga;

    internal NagaMoveControl(Naga naga) : base(naga) => _naga = naga;

    public override void Tick()
    {
        _naga.Xxa = _naga.Movement.Mood switch
        {
            NagaMood.Daze => 0.0f,
            NagaMood.Charge or NagaMood.Intimidate => _naga.Xxa * Settling,
            _ => Mth.Cos(_naga.TickCount * SwayPace) * SwayWidth
        };
        base.Tick();
    }
}
