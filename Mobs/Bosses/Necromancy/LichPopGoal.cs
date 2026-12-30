using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

internal sealed class LichPopGoal : Goal
{
    private const double Reach = 32.0;
    private const double Climb = 16.0;
    private const float Healing = 2.0f;

    private readonly Lich _lich;

    internal LichPopGoal(Lich lich)
    {
        _lich = lich;
        SetRequiredControlFlags(1 | 2);
    }

    public override string GetName() => "LichPop";

    public override bool CanUse() =>
        !_lich.IsShadow && _lich.PopRest == 0 && _lich.GetHealth() < _lich.GetMaxHealth() && FindPrey() != null;

    public override void Start() => _lich.RaiseLifeScepter();

    public override void Stop() => _lich.LowerLifeScepter();

    public override void Tick()
    {
        if (!_lich.IsVanished && _lich.ScepterRest <= 0 && FindPrey() is { } prey)
            _lich.Devour(prey, Healing);
    }

    private Mob FindPrey()
    {
        foreach (Entity entity in _lich.Level.GetEntitiesOfClass(typeof(Mob),
                     _lich.BoundingBox.Grow(Reach, Climb, Reach)))
            if (entity is Mob mob && mob.IsAlive() && MobTag.LichPrey.Contains(mob) && _lich.CanSee(mob))
                return mob;
        return null;
    }
}
