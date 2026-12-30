using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Goals;

internal sealed class BoredLookGoal : Goal
{
    private const float Odds = 0.02f;
    private const int ShortestTicks = 20;
    private const int ExtraTicks = 20;

    private readonly Mob _mob;
    private double _x;
    private double _z;
    private int _ticks;

    internal BoredLookGoal(Mob mob)
    {
        _mob = mob;
        SetRequiredControlFlags(1 | 2);
    }

    public override string GetName() => "BoredLook";

    public override bool CanUse() => _mob.GetTarget() == null && _mob.GetRandom().NextFloat() < Odds;

    public override bool CanContinueToUse() => _mob.GetTarget() == null && _ticks >= 0;

    public override void Start()
    {
        float angle = 2.0f * Mth.PI * _mob.GetRandom().NextFloat();
        _x = Mth.Cos(angle);
        _z = Mth.Sin(angle);
        _ticks = ShortestTicks + _mob.GetRandom().NextInt(ExtraTicks);
    }

    public override void Tick()
    {
        --_ticks;
        _mob.GetLookControl().SetLookAt(_mob.X + _x, _mob.Y + _mob.GetEyeHeight(), _mob.Z + _z,
            _mob.GetMaxHeadYRot(), _mob.GetMaxHeadXRot());
    }
}
