using Arc.Api.Client.Item;
using Arc.Api.Tags;
using ArcTwilightForest.Notices;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering;

internal static class UnfinishedTooltip
{
    private static readonly Tag<Item> s_unfinished = TagRegistry.Item(TwilightRegistry.Id("wip"));

    internal static void Register()
    {
        ItemTooltipCallback.Event.Register((stack, context, lines) =>
        {
            if (s_unfinished.Contains(stack.GetItem()))
                HoverLines.AddRed(lines, "misc.twilightforest.wip");
        });
    }
}
