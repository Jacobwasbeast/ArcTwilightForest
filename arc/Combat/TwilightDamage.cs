using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Network.Packets.Clientbound;

namespace ArcTwilightForest.Combat;

internal sealed class TwilightDamage : DamageSource
{
    private readonly string _death;

    private TwilightDamage(string death) : base(ChatPacketMessage.DeathGeneric) => _death = death;

    internal static TwilightDamage ThornBush { get; } = new(" walked into some thorns");
    internal static TwilightDamage Oreberry { get; } = new(" was stabbed to death by an oreberry bush");

    public override ClientboundChatPacket GetDeathMessagePacket(LivingEntity entity)
    {
        LivingEntity killer = entity.GetKillCredit();
        string escape = killer == null ? "" : " while escaping " + killer.GetNetworkName();
        return new ClientboundChatPacket(entity.GetNetworkName() + _death + escape, ChatPacketMessage.Text, -1);
    }

    public override DamageSource Copy() => this;
}
