using Arc;
using ArcTwilightForest.Maps;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Items;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(ItemFrame))]
public static class FramedMapHooks
{
    [WrapCall("RemoveFramedMap", "ItemInstance::GetItem")]
    public static bool Showing(ItemInstance stack, ref Item result) => TwilightMaps.ShowAsMap(stack, ref result);
}
