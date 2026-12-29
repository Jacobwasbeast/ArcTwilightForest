using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Tower;

internal sealed class WakeBorersGoal : Goal
{
    private const int DelayTicks = 20;
    private const int Reach = 10;
    private const int Height = 5;

    private readonly Mob _mob;
    private int _delay;

    internal WakeBorersGoal(Mob mob) => _mob = mob;

    public override string GetName() => "WakeBorers";

    public override bool CanUse() => _delay > 0;

    public override void Tick()
    {
        if (--_delay > 0)
            return;
        var center = new BlockPos(_mob);
        for (int y = 0; y <= Height && y >= -Height; y = Next(y))
        for (int x = 0; x <= Reach && x >= -Reach; x = Next(x))
        for (int z = 0; z <= Reach && z >= -Reach; z = Next(z))
        {
            if (Wake(center.Offset(x, y, z)) && _mob.GetRandom().NextBoolean())
                return;
        }
    }

    internal void Alarm()
    {
        if (_delay == 0)
            _delay = DelayTicks;
    }

    private static int Next(int offset) => (offset <= 0 ? 1 : 0) - offset;

    private bool Wake(BlockPos pos)
    {
        Level level = _mob.Level;
        if (level.GetBlock(pos) != TowerMonsters.InfestedTowerwood)
            return false;
        if (Griefing.IsAllowed(level))
            level.DestroyBlock(pos, true);
        else
            level.SetBlockAndUpdate(pos, TowerMonsters.Towerwood.DefaultBlockState);
        return true;
    }
}
