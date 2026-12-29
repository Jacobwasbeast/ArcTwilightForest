using Arc.Api.Entity.Event;
using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.GameRules;
using ConsolesForever.Network.Packets.Clientbound;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Combat;

internal static class DeathNotice
{
    internal static Identifier Channel { get; } = TwilightRegistry.Id("death");

    internal static void Register() => ServerLivingEntityEvents.AfterDeath.Register(Send);

    private static void Send(LivingEntity entity, DamageSource source)
    {
        if (entity is not ServerPlayer { Connection: not null } player ||
            !player.Level.GetGameRules().GetBoolean((int)GameRulesRule.Showdeathmessages))
            return;
        ClientboundChatPacket packet = player.GetCombatTracker().GetDeathMessagePacket();
        if (packet.Message == ChatPacketMessage.Text)
            ServerPlayNetworking.Send(player, Channel, PacketByteBufs.Create().WriteString(packet.Strings[0]));
    }
}
