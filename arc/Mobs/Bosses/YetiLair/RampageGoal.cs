using ArcTwilightForest.Projectiles;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.YetiLair;

internal sealed class RampageGoal : Goal
{
    private const int Windup = 20;
    private const int Duration = 360;
    private const int WideFallInterval = 20;
    private const int WideFallRange = 30;
    private const int WideFallHang = 80;
    private const int FinalTicks = 80;
    private const int FinalFallRange = 15;
    private const int AimedInterval = 40;
    private const int ShortHang = 40;
    private const float RoarVolume = 4.0f;
    private const float HeadTurn = 10.0f;
    private const double Hop = 0.4;

    private readonly AlphaYeti _yeti;
    private int _windup = Windup;
    private int _left;

    internal RampageGoal(AlphaYeti yeti)
    {
        _yeti = yeti;
        SetRequiredControlFlags(1 | 4);
    }

    public override string GetName() => "Rampage";

    public override bool CanUse()
    {
        if (_yeti.GetTarget() != null && _yeti.IsAngered)
            --_windup;
        return _windup <= 0;
    }

    public override bool CanContinueToUse() => _left > 0;

    public override void Start()
    {
        _left = Duration;
        _yeti.IsRampaging = true;
        _yeti.PlaySound(BossSounds.YetiRoar, RoarVolume, _yeti.GetVoicePitch());
    }

    public override void Stop()
    {
        _windup = Windup;
        _yeti.IsRampaging = false;
        _yeti.IsTired = true;
    }

    public override void Tick()
    {
        --_left;
        if (_yeti.GetTarget() is { } target)
            _yeti.GetLookControl().SetLookAt(target, HeadTurn, _yeti.GetMaxHeadXRot());
        if (_yeti.OnGround)
        {
            _yeti.Xd = 0.0;
            _yeti.Yd = Hop;
            _yeti.Zd = 0.0;
        }

        _yeti.Smash(_yeti.BoundingBox.Grow(1.0, 2.0, 1.0).Move(0.0, 2.0, 0.0));
        if (_left % WideFallInterval == 0)
        {
            Icefall.Around(_yeti, WideFallRange, WideFallHang);
            if (_left < FinalTicks)
                Icefall.Around(_yeti, FinalFallRange, ShortHang);
        }

        if (_left % AimedInterval != 0)
            return;
        Icefall.Onto(_yeti, ShortHang);
        TossBomb();
    }

    private void TossBomb()
    {
        Random random = _yeti.GetRandom();
        float reach = 0.5f + random.NextFloat() * 0.5f;
        float lift = 0.5f + random.NextFloat() * 0.3f;
        float angle = random.NextFloat() * Mth.PI * 2.0f;
        var bomb = new IceBomb(_yeti.Level, _yeti);
        bomb.Shoot(reach * Mth.Cos(angle), lift, reach * Mth.Sin(angle), 0.4f + random.NextFloat() * 0.3f, 0.0f);
        _yeti.Throw(bomb);
    }
}
