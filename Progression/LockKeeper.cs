using ArcTwilightForest.Landmarks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Progression;

internal static class LockKeeper
{
    private const int Interval = 20;

    internal static void Tick(ServerLevel level)
    {
        if (LandmarkAtlas.Of(level) is not { } atlas)
            return;
        foreach (Player player in level.Players)
        {
            if (player.TickCount % Interval == 0)
                Check(level, atlas, player);
        }
    }

    private static void Check(ServerLevel level, LandmarkAtlas atlas, Player player)
    {
        var pos = new BlockPos(player);
        bool isBound = ProgressionRule.Binds(player);
        LandmarkPlan closed = isBound
            ? atlas.FindLandmark(pos.X >> 4, pos.Z >> 4, plan => LandmarkLock.Find(plan, player) != null)
            : null;
        LockView.Update(player, ProgressionRule.IsEnforced(level), closed);
        if (!isBound || BiomeLock.Find(level, pos, player) is not { } biomeLock)
            return;
        biomeLock.Penalty.Apply(player);
        LandmarkLock.Get(biomeLock.Hint).Scout.TrySend(level, player, pos);
    }
}
