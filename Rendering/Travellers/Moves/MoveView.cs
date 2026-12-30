using Arc.Api.Client.Networking;
using ArcTwilightForest.Travellers.Moves;
using ConsolesForever.Client.Players;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Rendering.Travellers.Moves;

internal static class MoveView
{
    internal static void Register() => ClientPlayNetworking.RegisterGlobalReceiver(GearMoves.Channel,
        (client, handler, buffer, sender) =>
        {
            int id = buffer.ReadVarInt();
            var move = (GearMove)buffer.ReadByte();
            foreach (MultiplayerLocalPlayer watcher in client.LocalPlayers)
            {
                if (watcher == null || watcher.PacketListener != handler)
                    continue;
                if (watcher.Level.GetEntity(id) is Player mover)
                    Show(mover, move);
                return;
            }
        });

    private static void Show(Player mover, GearMove move)
    {
        GearMoves.Show(mover, move);
        if (move == GearMove.DoubleJump)
            WingGust.Blow(mover);
    }
}
