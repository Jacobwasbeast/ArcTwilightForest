using Arc;
using ArcTwilightForest.Maps;
using ConsolesForever.Client.Renderer.Entities.Decoration;
using ConsolesForever.Items;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(ItemFrameRenderer))]
public static class HungMapHooks
{
    [WrapCall("DrawItem", "ItemInstance::GetItem")]
    public static bool Showing(ItemInstance stack, ref Item result) => TwilightMaps.ShowAsMap(stack, ref result);

    [WrapCall("Render", "ItemInstance::GetItem")]
    public static bool Backing(ItemInstance stack, ref Item result) => TwilightMaps.ShowAsMap(stack, ref result);
}
