using ArcTwilightForest.Combat;
using ArcTwilightForest.Sounds;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;

namespace ArcTwilightForest.Gear;

public sealed class GlassSwordItem : ForestSwordItem
{
    private const float BreakPitch = 0.5f;

    internal GlassSwordItem() : base(GearMetal.Glass, GearTraits.Uncommon)
    {
    }

    public override bool HurtEnemy(ItemInstance itemInstance, LivingEntity target, LivingEntity attacker)
    {
        if (target.Level.IsClientSide)
            return true;
        GlassShards.Scatter(target);
        if (attacker is Player { Abilities.Instabuild: true } || Holds(itemInstance, attacker))
            return true;
        attacker.Level.PlaySound(null, attacker.X, attacker.Y, attacker.Z, TwilightSounds.GlassSwordBreak,
            attacker.GetSoundSource(), 1.0f, BreakPitch, TwilightSounds.Range);
        attacker.BreakItem(itemInstance);
        itemInstance.Shrink(1);
        return true;
    }

    private static bool Holds(ItemInstance stack, LivingEntity attacker)
    {
        int unbreaking = EnchantmentHelper.GetItemEnchantmentLevel(Enchantments.Unbreaking, stack);
        return unbreaking > 0 && attacker.Level.Random.NextInt(unbreaking + 1) > 0;
    }
}
