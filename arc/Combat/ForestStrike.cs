using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Network.Packets.Clientbound;

namespace ArcTwilightForest.Combat;

internal sealed class ForestStrike : IndirectEntityDamageSource
{
    private readonly string _death;

    internal ForestStrike(string death, Entity direct, Entity attacker)
        : base(ChatPacketMessage.DeathGeneric, ChatPacketMessage.DeathGeneric, direct, attacker, null)
    {
        _death = death;
    }

    internal static ForestStrike Freeze(Entity direct, Entity attacker) =>
        new("{0} was frozen by {1} using an Ice Bomb", direct, attacker);

    internal static ForestStrike Worm(Entity direct, Entity attacker) =>
        new("{0} was shot by Moonworm", direct, attacker);

    internal static ForestStrike Spike(Entity direct, Entity attacker) =>
        new("{0} was skewered by {1}", direct, attacker);

    internal static DamageSource Twilight(Entity direct, Entity attacker) =>
        new ForestStrike("{0} was fried by {1}'s magic", direct, attacker).SetProjectile();

    internal static DamageSource Drain(Entity attacker) =>
        new ForestStrike("{0}'s life was drained by {1}", attacker, attacker).BypassArmor();

    public override ClientboundChatPacket GetDeathMessagePacket(LivingEntity victim)
    {
        string attacker = (GetEntity() ?? GetDirectEntity()).GetNetworkName();
        return new ClientboundChatPacket(string.Format(_death, victim.GetNetworkName(), attacker),
            ChatPacketMessage.Text, -1);
    }

    public override DamageSource Copy() => this;
}
