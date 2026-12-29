using System;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Monsters.Goblins;

internal sealed class KnightMeleeGoal : MeleeAttackGoal
{
    private readonly Func<bool> _isSpearing;

    internal KnightMeleeGoal(PathfinderMob knight, Func<bool> isSpearing) : base(knight, 1.0, false) =>
        _isSpearing = isSpearing;

    public override string GetName() => "KnightMelee";

    public override bool CanUse() => !_isSpearing() && base.CanUse();
}
