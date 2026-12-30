using Arc;
using ArcTwilightForest.Maps;
using ConsolesForever.Server.Levels;
using ConsolesForever.Items;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(TrackedEntity))]
public static class SentMapHooks
{
    [WrapCall("Tick", "ItemInstance::GetItem")]
    public static bool Showing(ItemInstance stack, ref Item result) => TwilightMaps.ShowAsMap(stack, ref result);
}
