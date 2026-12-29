using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Threads;
using ArcTwilightForest.Travellers;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Threads;

internal static class ThreadSight
{
    private const int LargeSpool = 32;
    private const int Spool = 16;
    private const int Bundle = 4;
    private const float LargeSpoolSize = 1.0f;
    private const float SpoolSize = 0.5f;
    private const float BundleSize = 0.25f;

    private static readonly bool[] s_isOff = new bool[Minecraft.GetInstance().LocalPlayers.Length];

    internal static void Register()
    {
        BlockEntityRendererRegistry.Instance.Register(TwilightThreads.ThreadType,
            dispatcher => new RedThreadRenderer());
        Item thread = Item.ByBlock(TwilightThreads.RedThread);
        ItemModelRegistry.RegisterModel(thread, TwilightRegistry.Id("item/red_thread"));
        ItemModelRegistry.RegisterPredicate(thread, TwilightRegistry.Id("size"),
            (stack, level, holder) => stack.GetCount() switch
            {
                >= LargeSpool => LargeSpoolSize,
                >= Spool => SpoolSize,
                >= Bundle => BundleSize,
                _ => 0.0f
            });
    }

    internal static bool CanToggle(LocalPlayer player) => Upgrades.RedThreadVision.IsWorking(player);

    internal static void Toggle(LocalPlayer player) => s_isOff[player.UserIndex] ^= true;

    internal static bool IsSharp(LocalPlayer player)
    {
        if (player == null)
            return false;
        Item thread = Item.ByBlock(TwilightThreads.RedThread);
        return player.GetMainHandItem().GetItem() == thread || player.GetOffhandItem().GetItem() == thread ||
               (!s_isOff[player.UserIndex] && CanToggle(player));
    }
}
