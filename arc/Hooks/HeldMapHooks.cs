using Arc;
using ArcTwilightForest.Maps;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Items;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(ItemInHandRenderer))]
public static class HeldMapHooks
{
    [WrapCall("RenderArmWithItem", "ItemInstance::GetItem")]
    public static bool Showing(ItemInstance stack, ref Item result) => TwilightMaps.ShowAsMap(stack, ref result);
}
