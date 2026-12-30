using System.Collections.Generic;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Feats;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Sounds;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Gear;

public sealed class GlassSwordItem : ForestSwordItem
{
    private const string EndlessKey = "Endless";
    private const string Description = "item.twilightforest.glass_sword.desc";
    private const string UnbreakableKey = "Unbreakable";
    private const float BreakPitch = 0.5f;

    internal GlassSwordItem() : base(GearMetal.Glass, GearTraits.Uncommon)
    {
    }

    internal static ItemInstance MakeEndless(Item sword)
    {
        var stack = new ItemInstance(sword) { Tag = new CompoundTag() };
        stack.Tag.PutBoolean(EndlessKey, true);
        stack.Tag.PutBoolean(UnbreakableKey, true);
        return stack;
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        base.AppendHoverText(itemInstance, player, lines, advanced);
        if (IsEndless(itemInstance))
            HoverLines.AddGray(lines, Description);
    }

    public override bool HurtEnemy(ItemInstance itemInstance, LivingEntity target, LivingEntity attacker)
    {
        if (target.Level.IsClientSide)
            return true;
        GlassShards.Scatter(target);
        if (attacker is Player { Abilities.Instabuild: true } || IsEndless(itemInstance) ||
            Holds(itemInstance, attacker))
            return true;
        attacker.Level.PlaySound(null, attacker.X, attacker.Y, attacker.Z, TwilightSounds.GlassSwordBreak,
            attacker.GetSoundSource(), 1.0f, BreakPitch, TwilightSounds.Range);
        GearFeats.SwordShattered.Give(attacker as Player);
        attacker.BreakItem(itemInstance);
        itemInstance.Shrink(1);
        return true;
    }

    private static bool IsEndless(ItemInstance stack) => stack.Tag != null && stack.Tag.GetBoolean(EndlessKey);

    private static bool Holds(ItemInstance stack, LivingEntity attacker)
    {
        int unbreaking = EnchantmentHelper.GetItemEnchantmentLevel(Enchantments.Unbreaking, stack);
        return unbreaking > 0 && attacker.Level.Random.NextInt(unbreaking + 1) > 0;
    }
}
