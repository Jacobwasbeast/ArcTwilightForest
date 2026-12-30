using Arc.Api.Client.Models;
using Arc.Api.Util;
using ArcTwilightForest.Annihilation;
using ArcTwilightForest.Bows;
using ArcTwilightForest.Magnets;
using ArcTwilightForest.Projectiles;
using ArcTwilightForest.Trinkets;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering;

internal static class PulledItems
{
    private const float TicksPerPull = 20.0f;

    internal static void Register()
    {
        Register(TwilightMagnets.OreMagnet);
        Register(TwilightBows.Triple);
        Register(TwilightBows.Seeker);
        Register(TwilightBows.Ender);
        ItemModelRegistry.RegisterPredicate(TwilightProjectiles.MoonwormQueen,
            new Identifier(TwilightForestMod.Id, "alt"),
            (stack, level, holder) => IsPulling(stack, holder) && IsPulsing(holder.GetTicksUsingItem()) ? 1.0f : 0.0f);
        ItemModelRegistry.RegisterPredicate(TwilightProjectiles.BlockAndChain,
            new Identifier(TwilightForestMod.Id, "thrown"),
            (stack, level, holder) => ChainBlockItem.IsThrown(stack) ? 1.0f : 0.0f);
        ItemModelRegistry.RegisterPredicate(TwilightTrinkets.Horn, new Identifier(TwilightForestMod.Id, "tooting"),
            (stack, level, holder) => IsPulling(stack, holder) ? 1.0f : 0.0f);
        ItemModelRegistry.RegisterPredicate(TwilightAnnihilation.Cube, new Identifier(TwilightForestMod.Id, "thrown"),
            (stack, level, holder) => AnnihilationCubeItem.IsThrown(stack) ? 1.0f : 0.0f);
    }

    private static void Register(Item item)
    {
        ItemModelRegistry.RegisterPredicate(item, new Identifier("minecraft:pull"),
            (stack, level, holder) => IsPulling(stack, holder) ? holder.GetTicksUsingItem() / TicksPerPull : 0.0f);
        ItemModelRegistry.RegisterPredicate(item, new Identifier("minecraft:pulling"),
            (stack, level, holder) => IsPulling(stack, holder) ? 1.0f : 0.0f);
    }

    private static bool IsPulsing(int ticks) => ticks >= MoonwormQueenItem.FiringTime && ticks / 2 % 2 == 0;

    private static bool IsPulling(ItemInstance stack, LivingEntity holder)
    {
        return holder != null && holder.IsUsingItem() && holder.UseItem == stack;
    }
}
