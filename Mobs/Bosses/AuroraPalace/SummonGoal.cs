using ConsolesForever.Entities;

namespace ArcTwilightForest.Mobs.Bosses.AuroraPalace;

internal sealed class SummonGoal : HoverGoal
{
    private const float Height = 6.0f;
    private const float Radius = 6.0f;
    private const double Reach = 3.0;
    private const double Lift = 0.05;
    private const float TurnSpeed = 30.0f;
    private const int Patience = 80;
    private const int MostMinions = 4;

    private int _seekTime;

    internal SummonGoal(SnowQueen queen) : base(queen, QueenPhase.Summon, Height, Radius)
    {
    }

    public override string GetName() => "QueenSummon";

    public override bool CanUse() => base.CanUse() && Queen.GetSensing().CanSee(Queen.GetTarget());

    protected override bool Continues() => _seekTime <= Patience;

    protected override void Act(LivingEntity target)
    {
        ++_seekTime;
        if (IsNear(Reach))
        {
            if (Queen.SummonsLeft > 0 && Queen.CountMinions() < MostMinions)
                Queen.SummonMinion(target);
            PickSpot(target);
        }

        DriftToSpot(Lift, 0.0);
        Watch(target, TurnSpeed);
    }

    protected override void PickSpot(LivingEntity target)
    {
        base.PickSpot(target);
        _seekTime = 0;
    }
}
