using ConsolesForever.Entities.Ai.Goals;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

internal sealed class LichAbsorbGoal : Goal
{
    private readonly Lich _lich;

    internal LichAbsorbGoal(Lich lich)
    {
        _lich = lich;
        SetRequiredControlFlags(1 | 2);
    }

    public override string GetName() => "LichAbsorb";

    public override bool CanUse() =>
        _lich.GetHealth() < _lich.GetMaxHealth() / 2.0f && _lich.Servants.All.Count > 0;

    public override void Start() => _lich.RaiseLifeScepter();

    public override void Stop() => _lich.LowerLifeScepter();

    public override void Tick()
    {
        if (_lich.IsVanished || _lich.ScepterRest > 0 || _lich.Servants.All.Count == 0)
            return;
        LichMinion minion = _lich.Servants.All[0];
        _lich.Devour(minion, minion.GetHealth());
    }
}
