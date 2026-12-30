using System.Collections.Generic;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Notices;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Trinkets;

public sealed class PocketWatchItem : UncommonItem
{
    private const int HotbarSlots = 9;
    private const int EffectTicks = 5;
    private const int RenewTicks = 2;

    internal PocketWatchItem()
    {
        SetMaxStackSize(1);
    }

    internal static bool IsQuiet(MobEffectInstance effect) => !effect.Visible && effect.Duration <= EffectTicks;

    internal static bool IsHeldBy(LivingEntity entity)
    {
        return entity.GetMainHandItem().GetItem() is PocketWatchItem ||
               entity.GetOffhandItem().GetItem() is PocketWatchItem;
    }

    public override void InventoryTick(ItemInstance itemInstance, Level level, Entity entity, int slot, bool selected)
    {
        if (level.IsClientSide || entity is not LivingEntity living || slot is < 0 or >= HotbarSlots)
            return;
        Quicken(living, MobEffects.MovementSpeed);
        Quicken(living, MobEffects.Jump);
        if (IsHeldBy(living))
            Quicken(living, MobEffects.DigSpeed);
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        HoverLines.AddGray(lines, "item.twilightforest.pocket_watch.desc");
    }

    private static void Quicken(LivingEntity entity, MobEffect effect)
    {
        MobEffectInstance running = entity.GetEffect(effect);
        if (running == null || running.Duration <= RenewTicks)
            entity.AddEffect(new MobEffectInstance(effect, EffectTicks, 0, false, false), entity);
    }
}
