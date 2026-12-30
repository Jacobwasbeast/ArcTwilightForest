using ConsolesForever.Entities.Ai.Selectors;
using ConsolesForever.Entities.Ai.Goals;

namespace ArcTwilightForest.Mobs.Monsters.Goblins;

internal sealed class HoldStillGoal : Goal
{
    private readonly LowerGoblinKnight _knight;

    internal HoldStillGoal(LowerGoblinKnight knight)
    {
        _knight = knight;
        SetRequiredControlFlags(1 | 2);
    }

    public override string GetName() => "HoldStill";

    public override bool CanUse() => _knight.Partner is { IsSpearing: true } && _knight.GetTarget() is { } target &&
                                     target.IsAlive() && EntitySelector.NoCreativeOrSpectator.Apply(target);
}
