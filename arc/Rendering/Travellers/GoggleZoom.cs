using Arc.Api.Client.Networking;
using ArcTwilightForest.Sounds;
using ArcTwilightForest.Travellers;
using ArcTwilightForest.Travellers.Moves;
using ConsolesForever.Client.Players;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Rendering.Travellers;

internal static class GoggleZoom
{
    private const int Pads = 4;
    private const float Zoomed = 0.3f;
    private const float TurnShare = 0.35f;
    private const float Ease = 0.5f;

    private static readonly float[] s_view = { 1.0f, 1.0f, 1.0f, 1.0f };
    private static readonly float[] s_lastView = { 1.0f, 1.0f, 1.0f, 1.0f };
    private static readonly bool[] s_isLatched = new bool[Pads];

    internal static void Register() => ClientPlayNetworking.RegisterGlobalReceiver(GearButtons.Channel,
        (client, handler, buffer, sender) =>
        {
            int id = buffer.ReadVarInt();
            var button = (GearButton)buffer.ReadByte();
            foreach (MultiplayerLocalPlayer watcher in client.LocalPlayers)
            {
                if (watcher == null || watcher.PacketListener != handler)
                    continue;
                if (watcher.Level.GetEntity(id) is Player wearer)
                    GearMotion.Of(wearer).IsZooming = button == GearButton.ZoomIn;
                return;
            }
        });

    internal static bool IsPossible(Player player) => TravellersItem.IsWorn(player, TravellersGear.Goggles);

    internal static bool IsActive(LivingEntity wearer) =>
        wearer is Player player && GearMotion.Of(player).IsZooming && IsPossible(player);

    internal static void Latch(LocalPlayer player) => s_isLatched[player.UserIndex] ^= true;

    internal static void Tick(LocalPlayer player, bool isHeld)
    {
        int pad = player.UserIndex;
        bool isPossible = IsPossible(player);
        s_isLatched[pad] &= isPossible;
        bool isZooming = isPossible && (isHeld || s_isLatched[pad]);
        GearMotion motion = GearMotion.Of(player);
        s_lastView[pad] = s_view[pad];
        s_view[pad] += ((isZooming ? Zoomed : 1.0f) - s_view[pad]) * Ease;
        if (motion.IsZooming == isZooming)
            return;
        motion.IsZooming = isZooming;
        player.Level.PlaySound(player, player.X, player.Y, player.Z,
            isZooming ? TwilightSounds.ZoomIn : TwilightSounds.ZoomOut, SoundSource.Players, 1.0f, 1.0f,
            TwilightSounds.Range);
        GearBindings.Send(player, isZooming ? GearButton.ZoomIn : GearButton.ZoomOut);
    }

    internal static float FindView(LocalPlayer player, float partialTick)
    {
        int pad = player.UserIndex;
        return s_lastView[pad] + (s_view[pad] - s_lastView[pad]) * partialTick;
    }

    internal static float FindTurnShare(Entity turning) =>
        turning is LocalPlayer player && GearMotion.Of(player).IsZooming ? TurnShare : 1.0f;
}
