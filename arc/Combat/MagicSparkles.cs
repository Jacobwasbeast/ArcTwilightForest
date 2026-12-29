using ConsolesForever.Entities;
using ConsolesForever.Network.Packets.Clientbound.Entities;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Combat;

internal static class MagicSparkles
{
    private const int MagicHit = 5;

    internal static void Show(LivingEntity target)
    {
        if (target.Level is ServerLevel level)
            level.Tracker.BroadcastAndSend(target, new ClientboundAnimatePacket(target, MagicHit));
    }
}
