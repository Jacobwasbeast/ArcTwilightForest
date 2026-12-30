using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Entities;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Scepters;

internal static class MagicTrail
{
    internal static Identifier Channel { get; } = new(TwilightForestMod.Id, "magic_trail");

    internal static void Send(LivingEntity caster, Entity from, Entity to, int colour)
    {
        foreach (ServerPlayer watcher in PlayerLookup.Tracking(caster))
            if (watcher.Connection != null)
                ServerPlayNetworking.Send(watcher, Channel, PacketByteBufs.Create()
                    .WriteDouble(from.X).WriteDouble(from.Y + from.GetEyeHeight()).WriteDouble(from.Z)
                    .WriteDouble(to.X).WriteDouble(to.Y + to.GetEyeHeight()).WriteDouble(to.Z).WriteInt(colour));
    }
}
