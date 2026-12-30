using Arc.Api.Client.Networking;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Scepters;
using ConsolesForever.Client.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Scepters;

internal static class MagicTrailView
{
    private const int Dots = 60;
    private const double Lift = 0.2;
    private const double Spread = 0.005;

    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(MagicTrail.Channel, (client, handler, buffer, sender) =>
        {
            var from = new Vector3d(buffer.ReadDouble(), buffer.ReadDouble(), buffer.ReadDouble());
            var to = new Vector3d(buffer.ReadDouble(), buffer.ReadDouble(), buffer.ReadDouble());
            int colour = buffer.ReadInt();
            foreach (MultiplayerLocalPlayer player in client.LocalPlayers)
            {
                if (player == null || player.PacketListener != handler)
                    continue;
                Draw(player.Level, from, to, colour);
                return;
            }
        });
    }

    private static void Draw(Level level, Vector3d from, Vector3d to, int colour)
    {
        Random random = level.Random;
        Vector3d way = to - from;
        for (int i = 0; i < Dots; ++i)
        {
            Vector3d dot = from + way * (i / (Dots - 1.0));
            MagicDust.Add(level, dot.X + random.NextGaussian() * Spread,
                dot.Y + Lift + random.NextGaussian() * Spread, dot.Z + random.NextGaussian() * Spread, colour);
        }
    }
}
