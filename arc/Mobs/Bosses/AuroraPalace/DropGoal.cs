using ConsolesForever.Entities;

namespace ArcTwilightForest.Mobs.Bosses.AuroraPalace;

internal sealed class DropGoal : HoverGoal
{
    private const float Height = 6.0f;
    private const double Lift = 0.05;
    private const float TurnSpeed = 30.0f;
    private const int HoverTime = 80;
    private const int DropTime = 20;
    private const double SmashWidth = 1.0;
    private const double SmashHeight = 0.5;

    private int _seekTime;
    private int _hoverTime;
    private int _dropTime;
    private double _floor;

    internal DropGoal(SnowQueen queen) : base(queen, QueenPhase.Drop, Height, 0.0f)
    {
    }

    public override string GetName() => "QueenDrop";

    public override void Stop()
    {
        _hoverTime = 0;
        _dropTime = 0;
    }

    protected override bool Continues()
    {
        if (_seekTime > HoverTime)
            return false;
        if (IsNear(SeekReach))
            ++_hoverTime;
        else if (_dropTime >= DropTime)
        {
            Queen.CountDrop();
            return false;
        }

        return true;
    }

    protected override void Act(LivingEntity target)
    {
        if (_hoverTime > 0)
            ++_hoverTime;
        else
            ++_seekTime;
        if (_hoverTime < HoverTime)
        {
            DriftToSpot(Lift, 0.0);
            Watch(target, TurnSpeed);
            return;
        }

        ++_dropTime;
        if (Queen.Y > _floor)
            Queen.SmashIce(Queen.BoundingBox.Grow(SmashWidth, SmashHeight, SmashWidth));
    }

    protected override void PickSpot(LivingEntity target)
    {
        base.PickSpot(target);
        _floor = target.Y - 1.0;
        _seekTime = 0;
    }
}
