using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Tome;

internal sealed class TomeNavigation : FlyingPathNavigation
{
    private readonly Level _level;

    internal TomeNavigation(Mob mob, Level level) : base(mob, level)
    {
        _level = level;
        SetCanOpenDoors(false);
        SetCanFloat(false);
        SetCanPassDoors(true);
    }

    public override bool IsStableDestination(BlockPos pos) => !_level.IsEmptyBlock(pos.Below());
}
