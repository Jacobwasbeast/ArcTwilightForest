using ArcTwilightForest.Mobs.Bosses.Necromancy;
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
        new ForestStrike("{0} was killed by {1} using magic", direct, attacker).SetProjectile();

    internal static DamageSource Drain(Entity attacker) =>
        new ForestStrike("{0}'s life was drained by {1}", attacker, attacker).BypassArmor();

    internal static ForestStrike Axing(Entity attacker) => new("{0} was chopped up by {1}", attacker, attacker);

    internal static ForestStrike Clamp(Entity attacker) =>
        new("{0} was squeezed to death by {1}", attacker, attacker);

    internal static DamageSource Scorch(Entity attacker) =>
        new ForestStrike("{0} was scorched by {1}", attacker, attacker).SetIsFire();

    internal static DamageSource Yeet(Entity attacker) =>
        new ForestStrike("{0} was yeeted for the last time", attacker, attacker).BypassArmor();

    internal static ForestStrike Haunt(Entity attacker) => new("{0} joined the {1}'s haunt", attacker, attacker);

    internal static DamageSource LeafBrain(Entity direct, Entity attacker) =>
        Cast("{0}'s brain was turned into leaves by {1}", direct, attacker);

    internal static DamageSource LoseWords(Entity direct, Entity attacker) =>
        Cast("{0} was at a loss for words after being killed by {1}", direct, attacker);

    internal static DamageSource School(Entity direct, Entity attacker) =>
        Cast("{0} was schooled by {1}", direct, attacker);

    internal static DamageSource Snowball(Entity direct, Entity attacker) =>
        new ForestStrike("{0} lost a snowball fight to {1}", direct, attacker).SetProjectile();

    internal static ForestStrike Squash(Entity attacker) =>
        new("{0} was squashed like an ant by {1}", attacker, attacker);

    internal static ForestStrike Squish(Entity attacker) =>
        new("{0} was squashed by the Snow Queen", attacker, attacker);

    internal static ForestStrike Chill(Entity attacker) =>
        new("{0} was frozen to death by the Snow Queen", attacker, attacker);

    internal static ForestStrike StaleSandwich(Entity attacker) =>
        new("{0} was turned into a stale sandwich by {1}", attacker, attacker);

    internal static DamageSource Bolt(Entity direct, Entity attacker) =>
        Cast(attacker is Lich
            ? "The Lich's aim was better than {0}"
            : "The Lich and {1} had better aim than {0}", direct, attacker);

    internal static DamageSource Bomb(Entity direct, Entity attacker) =>
        Cast(attacker is Lich
            ? "{0} succumbed to the Lich's explosive magic"
            : "{0} succumbed to the Lich's explosive magic while escaping {1}", direct, attacker).SetExplosion();

    internal static DamageSource Slam(Entity attacker) =>
        new ForestStrike("{0} was chopped up by {1}", attacker, attacker).BypassArmor();

    internal static ForestStrike Bite(Entity attacker) =>
        new("{0}'s skin was ripped off by the Hydra", attacker, attacker);

    internal static DamageSource Roast(Entity attacker) =>
        new ForestStrike("{0} was roasted alive by the Hydra", attacker, attacker).SetIsFire();

    internal static DamageSource Mortar(Entity direct, Entity attacker) =>
        new ForestStrike("{0} burned to death", direct, attacker).SetIsFire();

    internal static DamageSource Remains(Entity remains, bool isOwn) =>
        new ForestStrike(isOwn
            ? "{0} was killed by the zombified remains of themselves"
            : "{0} was killed by the zombified remains of {1}", remains, remains).BypassArmor().SetMagic();

    public override ClientboundChatPacket GetDeathMessagePacket(LivingEntity victim)
    {
        string attacker = FighterNames.Of(GetEntity() ?? GetDirectEntity());
        return new ClientboundChatPacket(string.Format(_death, FighterNames.Of(victim), attacker),
            ChatPacketMessage.Text, -1);
    }

    public override DamageSource Copy() => this;

    private static DamageSource Cast(string death, Entity direct, Entity attacker) =>
        new ForestStrike(death, direct, attacker).BypassArmor().SetProjectile().SetMagic();
}
