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
    internal static DamageSource Fiery { get; } = new TwilightDamage(" walked onto a Fiery block").SetIsFire();
    internal static TwilightDamage Knightmetal { get; } = new(" was skewered by a Knightmetal block");
    internal static TwilightDamage Slider { get; } = new(" was sliced up by a Sliding Trap");
    internal static DamageSource Freeze { get; } = new TwilightDamage(" froze to death").BypassArmor();
    internal static DamageSource Expired { get; } =
        new TwilightDamage("'s life expired").BypassArmor().BypassInvul();
    internal static DamageSource FailedChallenge { get; } =
        new TwilightDamage(" failed to show their mettle and drank themselves to death").BypassArmor();
    internal static TwilightDamage ThrownAxe { get; } = new(" was decapitated by a thrown axe");
    internal static TwilightDamage ThrownPickaxe { get; } = new(" was decapitated by a thrown pickaxe");
    internal static TwilightDamage ThrownBlock { get; } = new(" was squashed by a thrown block");
    internal static DamageSource FallingIce { get; } =
        new TwilightDamage(" was squashed by a falling block").BypassMagic();
    internal static DamageSource GhastTear { get; } =
        new TwilightDamage(" was scalded by fiery tears").BypassArmor();
    internal static DamageSource FireJet { get; } = new TwilightDamage(" was burnt to a crisp").SetIsFire();

    internal static DamageSource AcidRain { get; } =
        new TwilightDamage(" went dancing in the acid rain").BypassArmor().SetMagic();
    internal static DamageSource OminousFire { get; } =
        new TwilightDamage(" was subsumed by ominous fire").BypassArmor().SetMagic();

    public override ClientboundChatPacket GetDeathMessagePacket(LivingEntity entity)
    {
        LivingEntity killer = entity.GetKillCredit();
        string escape = killer == null ? "" : " while escaping " + FighterNames.Of(killer);
        return new ClientboundChatPacket(FighterNames.Of(entity) + _death + escape, ChatPacketMessage.Text, -1);
    }

    public override DamageSource Copy() => this;
}
