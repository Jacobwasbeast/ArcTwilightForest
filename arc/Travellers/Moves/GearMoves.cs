using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Travellers.Moves;

internal static class GearMoves
{
    internal static Identifier Channel { get; } = new(TwilightForestMod.Id, "gear_move");

    internal static void Register()
    {
        GearMotion.Register();
        DoubleJump.Register();
        ServerPlayNetworking.RegisterGlobalReceiver(Channel, (server, player, handler, buffer, sender) =>
            Answer(player, (GearMove)buffer.ReadByte()));
    }

    internal static void Tick(Player player)
    {
        GearMotion motion = GearMotion.Of(player);
        if (GradualGlide.IsGliding(player, motion.LastY - player.Y))
            GradualGlide.Soften(player, motion.LastY - player.Y);
        WaterWalk.Splash(player, player.X - motion.LastX, player.Z - motion.LastZ);
        motion.LastX = player.X;
        motion.LastY = player.Y;
        motion.LastZ = player.Z;
        TickShared(player, motion);
    }

    internal static void TickShared(Player player, GearMotion motion)
    {
        DoubleJump.Tick(player, motion);
        SlimySoles.Tick(player, motion);
    }

    internal static void Show(Player player, GearMove move)
    {
        if (move == GearMove.DoubleJump)
            DoubleJump.BeatWings(player);
        else
            SideStep.BeatWings(player, move == GearMove.StepLeft);
    }

    private static void Answer(ServerPlayer player, GearMove move)
    {
        if (move == GearMove.DoubleJump)
        {
            if (player.OnGround || !Upgrades.DoubleJump.IsWorking(player))
                return;
            DoubleJump.Leap(player);
        }
        else
        {
            if (!Upgrades.SideStep.IsWorking(player))
                return;
            SideStep.Step(player, move == GearMove.StepLeft);
        }

        foreach (ServerPlayer watcher in PlayerLookup.Tracking(player))
            if (watcher != player)
                ServerPlayNetworking.Send(watcher, Channel,
                    PacketByteBufs.Create().WriteVarInt(player.Id).WriteByte((byte)move));
    }
}
