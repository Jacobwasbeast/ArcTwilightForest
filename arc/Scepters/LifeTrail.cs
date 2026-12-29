using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Scepters;

internal static class LifeTrail
{
    internal static Identifier Channel { get; } = new(TwilightForestMod.Id, "life_trail");

    internal static void Send(LivingEntity user, LivingEntity target)
    {
        foreach (ServerPlayer watcher in PlayerLookup.Tracking(user))
            if (watcher != user)
                Send(watcher, user, target);
        if (user is ServerPlayer self)
            Send(self, user, target);
    }

    private static void Send(ServerPlayer watcher, LivingEntity user, LivingEntity target)
    {
        if (watcher.Connection == null)
            return;
        Vec3 end = target.GetEyePosition(1.0f);
        ServerPlayNetworking.Send(watcher, Channel, PacketByteBufs.Create().WriteVarInt(user.Id)
            .WriteDouble(end.X).WriteDouble(end.Y).WriteDouble(end.Z));
    }
}
