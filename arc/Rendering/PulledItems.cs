using Arc.Api.Client.Models;
using Arc.Api.Util;
using ArcTwilightForest.Magnets;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering;

internal static class PulledItems
{
    private const float TicksPerPull = 20.0f;

    internal static void Register()
    {
        Register(TwilightMagnets.OreMagnet);
    }

    private static void Register(Item item)
    {
        ItemModelRegistry.RegisterPredicate(item, new Identifier("minecraft:pull"),
            (stack, level, holder) => IsPulling(stack, holder) ? holder.GetTicksUsingItem() / TicksPerPull : 0.0f);
        ItemModelRegistry.RegisterPredicate(item, new Identifier("minecraft:pulling"),
            (stack, level, holder) => IsPulling(stack, holder) ? 1.0f : 0.0f);
    }

    private static bool IsPulling(ItemInstance stack, LivingEntity holder)
    {
        return holder != null && holder.IsUsingItem() && holder.UseItem == stack;
    }
}
