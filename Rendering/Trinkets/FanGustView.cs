using Arc.Api.Client.Networking;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Trinkets;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Trinkets;

internal static class FanGustView
{
    private const int Puffs = 30;

    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(FanGust.Channel, (client, handler, buffer, sender) =>
        {
            var center = new Vector3d(buffer.ReadDouble(), buffer.ReadDouble(), buffer.ReadDouble());
            var push = new Vector3d(buffer.ReadDouble(), buffer.ReadDouble(), buffer.ReadDouble());
            foreach (MultiplayerLocalPlayer player in client.LocalPlayers)
            {
                if (player == null || player.PacketListener != handler)
                    continue;
                Draw(player.Level, center, push);
                return;
            }
        });
    }

    private static void Draw(Level level, Vector3d center, Vector3d push)
    {
        for (int i = 0; i < Puffs; ++i)
            level.AddParticle(ParticleType.ParticleCloud, center.X + Stray(level), center.Y + Stray(level),
                center.Z + Stray(level), push.X, push.Y, push.Z, null);
    }

    private static double Stray(Level level) => (level.Random.NextFloat() * 2.0 - 1.0) * FanGust.Radius;
}
