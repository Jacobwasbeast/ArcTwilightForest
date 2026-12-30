using Arc.Api.Client.Rendering;
using ArcTwilightForest.Flasks;
using ConsolesForever.Items;
using ConsolesForever.Items.Brewing;

namespace ArcTwilightForest.Rendering.Flasks;

internal static class FlaskRendering
{
    private const int NoTint = -1;

    internal static void Register()
    {
        FlaskIcons.Register(TwilightFlasks.Brittle, "brittle_potion_flask", "", "_labelled", "_splintered",
            "_damaged");
        FlaskIcons.Register(TwilightFlasks.Greater, "greater_potion_flask", "");
        ColorProviderRegistry.Item.Register(Tint, TwilightFlasks.Brittle, TwilightFlasks.Greater);
    }

    private static int Tint(ItemInstance stack, int layer) =>
        layer > 0 || FlaskContents.GetDoses(stack) == 0 ? NoTint : PotionUtils.GetColor(stack);
}
