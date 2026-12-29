using ConsolesForever.Entities.Ai.Selectors;
using ConsolesForever.Entities.Ai.Goals;

namespace ArcTwilightForest.Mobs.Monsters.Goblins;

internal sealed class SpearGoal : Goal
{
    private readonly UpperGoblinKnight _knight;

    internal SpearGoal(UpperGoblinKnight knight)
    {
        _knight = knight;
        SetRequiredControlFlags(1 | 2);
    }

    public override string GetName() => "Spear";

    public override bool CanUse() => _knight.IsSpearing && _knight.GetTarget() is { } target && target.IsAlive() &&
                                     EntitySelector.NoCreativeOrSpectator.Apply(target);

    public override void Tick()
    {
        if (_knight.SpearTicks == UpperGoblinKnight.SpearLands)
            _knight.LandSpear();
    }
}
