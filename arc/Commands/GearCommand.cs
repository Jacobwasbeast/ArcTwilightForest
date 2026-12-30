using System;
using Arc.Api.Brigadier.Arguments;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Brigadier.Context;
using Arc.Api.Command;
using ArcTwilightForest.Travellers;
using ConsolesForever.Items;
using ConsolesForever.Server.Commands;

namespace ArcTwilightForest.Commands;

internal static class GearCommand
{
    private const string Modifier = "modifier";
    private const string Texts = "commands.tffeature.";

    private static readonly string[] s_names = Array.ConvertAll(Upgrades.All, upgrade => upgrade.Name);

    internal static LiteralArgumentBuilder<CommandSource> Build() =>
        CommandManager.Literal("travellers_gear")
            .Then(CommandManager.Literal("add_modifier").Then(BuildModifier(Add)))
            .Then(CommandManager.Literal("remove_modifier").Then(BuildModifier(Remove)));

    private static RequiredArgumentBuilder<CommandSource, string> BuildModifier(
        Func<CommandSource, ItemInstance, Upgrade, int> change) =>
        CommandManager.Argument(Modifier, StringArgumentType.Word())
            .Suggests((context, builder) => CommandManager.SuggestMatching(s_names, builder))
            .Executes(context => Run(context, change));

    private static int Run(CommandContext<CommandSource> context,
        Func<CommandSource, ItemInstance, Upgrade, int> change)
    {
        CommandSource source = context.GetSource();
        string name = StringArgumentType.GetString(context, Modifier);
        if (source.Player is not { } player)
            return Reply.Refuse(source, Reply.PlayerNeeded);
        ItemInstance held = player.GetMainHandItem();
        if (held.GetItem() is not TravellersItem)
            return Reply.Refuse(source, Texts + "not_travellers_gear");
        int at = Array.IndexOf(s_names, name);
        return at < 0
            ? Reply.Refuse(source, Texts + "invalid_modifier", name)
            : change(source, held, Upgrades.All[at]);
    }

    private static int Add(CommandSource source, ItemInstance gear, Upgrade upgrade)
    {
        var item = (TravellersItem)gear.GetItem();
        if (Upgrades.Count(gear) >= item.UpgradeRoom)
            return Reply.Refuse(source, Texts + "too_many_modifiers");
        if (upgrade.IsOn(gear))
            return Reply.Refuse(source, Texts + "has_modifier", upgrade.TitleKey);
        if (upgrade.Slot != null && upgrade.Slot != item.Slot)
            return Reply.Refuse(source, Texts + "wrong_modifier_slot", upgrade.TitleKey);
        upgrade.Fit(gear);
        Reply.Say(source, Texts + "added_modifier", upgrade.TitleKey, gear.GetHoverName());
        return Reply.Done;
    }

    private static int Remove(CommandSource source, ItemInstance gear, Upgrade upgrade)
    {
        if (!upgrade.IsOn(gear))
            return Reply.Refuse(source, Texts + "no_modifier", upgrade.TitleKey);
        upgrade.Remove(gear);
        Reply.Say(source, Texts + "removed_modifier", upgrade.TitleKey, gear.GetHoverName());
        return Reply.Done;
    }
}
