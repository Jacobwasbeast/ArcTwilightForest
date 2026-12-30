using System.Collections.Generic;
using Arc.Api.Client.Item;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Travellers;
using ArcTwilightForest.Travellers.Storage;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Rendering.Travellers;

internal static class GearTooltip
{
    private const string Bullet = "- ";
    private const string AbilityPrefix = "travellers_gear.modifier.twilightforest.";

    internal static void Register() => ItemTooltipCallback.Event.Register((stack, context, lines) =>
    {
        if (stack.GetItem() is TravellersItem gear)
            Describe(stack, gear, lines);
    });

    private static void Describe(ItemInstance stack, TravellersItem gear, List<HtmlString> lines)
    {
        if (gear == TravellersGear.Gloves)
            HoverLines.AddGray(lines, "item.twilightforest.travellers_gloves.desc");
        if (gear.Ability != null)
            Add(lines, HoverLines.Fill("travellers_gear.ability", GearKeys.Name(AbilityPrefix + gear.Ability)),
                MinecraftColour.HTMLColor6);
        foreach (Upgrade upgrade in Upgrades.All)
        {
            if (!upgrade.IsOn(stack))
                continue;
            Add(lines, Bullet + GearKeys.Name(upgrade.TitleKey), MinecraftColour.HTMLColor7);
            Add(lines, HoverLines.Fill("travellers_gear.info_indent") + GearKeys.Name(upgrade.DescriptionKey),
                MinecraftColour.HTMLColor8);
        }

        for (int i = Upgrades.Count(stack); i < gear.UpgradeRoom; ++i)
            Add(lines, Bullet + HoverLines.Fill("travellers_gear.modifier.empty"), MinecraftColour.HTMLColor8);
        foreach (GearStore store in GearStore.All)
            if (store.Find(stack) != null)
                ListItems(lines, store.Read(stack));
    }

    private static void ListItems(List<HtmlString> lines, NonNullList<ItemInstance> items)
    {
        foreach (ItemInstance stored in items.Items)
            if (!stored.IsEmpty())
                HoverLines.AddPlain(lines, stored.GetHoverName() + " x" + stored.GetCount());
    }

    private static void Add(List<HtmlString> lines, string text, MinecraftColour colour) =>
        lines.Add(new HtmlString(text, colour, false, false, 0));
}
