using Arc.Api.Client.Item;
using ArcTwilightForest.Cloth;
using ArcTwilightForest.Notices;

namespace ArcTwilightForest.Rendering.Cloth;

internal static class ShroudTooltip
{
    internal static void Register()
    {
        ItemTooltipCallback.Event.Register((stack, context, lines) =>
        {
            if (Shroud.IsOn(stack))
                HoverLines.AddGray(lines, Shroud.Description);
        });
    }
}
