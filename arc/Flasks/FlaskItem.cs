using System.Collections.Generic;
using System.Globalization;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Brewing;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Flasks;

public sealed class FlaskItem : Item
{
    private const string Texts = "item.twilightforest.flask.";
    private const int DrinkTicks = 32;
    private const int StrongHarm = 6;
    private const float CrackVolume = 1.5f;
    private const float CrackPitch = 2.0f;
    private const float BreakPitch = 0.7f;

    private readonly bool _isBrittle;

    internal FlaskItem(bool isBrittle)
    {
        _isBrittle = isBrittle;
        if (!isBrittle)
            SetMaxStackSize(1);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsDrink;

    public override Rarity GetRarity(ItemInstance itemInstance) => _isBrittle ? Rarity.Common : Rarity.Uncommon;

    public override bool IsBarVisible(ItemInstance itemInstance) => FlaskContents.GetDoses(itemInstance) > 0;

    public override int GetBarWidth(ItemInstance itemInstance) =>
        FlaskContents.GetDoses(itemInstance) * MaxBarWidth / FlaskContents.MostDoses;

    public override int GetBarColour(ItemInstance itemInstance) => PotionUtils.GetColor(itemInstance);

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Drink;

    public override int GetUseDuration(ItemInstance itemInstance) => DrinkTicks;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance flask = player.GetItemInHand(hand);
        if (FlaskContents.GetDoses(flask) == 0)
            return new InteractionResultHolder(InteractionResult.Fail, flask);
        player.StartUsingItem(hand);
        return new InteractionResultHolder(InteractionResult.Success, flask);
    }

    public override ItemInstance FinishUsingItem(ItemInstance itemInstance, Level level, LivingEntity entity)
    {
        if (level.IsClientSide || FlaskContents.GetDoses(itemInstance) == 0)
            return itemInstance;
        Drink(itemInstance, entity);
        if (entity is Player drinker)
            FlaskStreak.Count(drinker, PotionUtils.GetPotion(itemInstance));
        if (entity is Player { Abilities.Instabuild: true })
            return itemInstance;
        ItemInstance used = itemInstance.Split(1);
        Empty(used, entity);
        if (itemInstance.IsEmpty())
            return used;
        if (!used.IsEmpty())
            Give((Player)entity, used);
        return itemInstance;
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        int doses = FlaskContents.GetDoses(itemInstance);
        int breakage = FlaskContents.GetBreakage(itemInstance);
        if (doses == 0)
        {
            HoverLines.AddGray(lines, Texts + "empty");
            HoverLines.AddGray(lines, Texts + "empty_description");
            return;
        }

        PotionUtils.AddPotionTooltip(itemInstance, lines, 1.0f, player);
        HoverLines.AddPlain(lines, doses.ToString(CultureInfo.InvariantCulture) + " / " +
                                   FlaskContents.MostDoses.ToString(CultureInfo.InvariantCulture));
        if (breakage > 0 && doses >= FlaskContents.MostDoses - breakage)
            HoverLines.AddGray(lines, Texts + "no_refill");
    }

    internal static void Give(Player player, ItemInstance stack)
    {
        if (!player.Inventory.Add(stack))
            player.Drop(stack, false);
    }

    private static void Drink(ItemInstance flask, LivingEntity entity)
    {
        foreach (MobEffectInstance effect in PotionUtils.GetMobEffects(flask))
        {
            if (effect.Effect == MobEffects.Harm != entity.IsInvertedHealAndHarm() && effect.Amplifier > 0)
                entity.Hurt(TwilightDamage.FailedChallenge, StrongHarm << effect.Amplifier);
            else if (effect.Effect.IsInstantenous())
                effect.Effect.ApplyInstantenousEffect(entity, entity, entity, effect.Amplifier, 1.0);
            else
                entity.AddEffect(new MobEffectInstance(effect), entity);
        }
    }

    private void Empty(ItemInstance flask, LivingEntity entity)
    {
        int breakage = _isBrittle ? FlaskContents.GetBreakage(flask) + 1 : 0;
        FlaskContents.RemoveDose(flask, breakage);
        if (!_isBrittle)
            return;
        bool isBroken = breakage >= FlaskContents.MostDoses;
        if (isBroken)
            flask.Shrink(1);
        entity.Level.PlaySound(null, entity.X, entity.Y, entity.Z,
            isBroken ? TwilightSounds.FlaskBreak : TwilightSounds.FlaskCrack, SoundSource.Players, CrackVolume,
            isBroken ? BreakPitch : CrackPitch, TwilightSounds.Range);
    }
}
