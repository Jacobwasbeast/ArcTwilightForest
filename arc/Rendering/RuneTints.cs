using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Rendering;

internal static class RuneTints
{
    private const int Pink = 0xFF00FF;
    private const int Yellow = 0xFFFF00;
    private const int Blue = 0x00FFFF;
    private const int Violet = 0x4B0082;

    internal static void Register()
    {
        Tint(Pink, TwilightMasonry.PinkRunes);
        Tint(Yellow, TwilightMasonry.YellowRunes);
        Tint(Blue, TwilightMasonry.BlueRunes);
        Tint(Violet, TwilightMasonry.VioletRunes);
    }

    private static void Tint(int color, Block block)
    {
        ColorProviderRegistry.Block.Register((state, view, pos, index) => color, block);
        ClientLifecycleEvents.ClientStarted.Register(client =>
            client.BlockColors.RegisterStateColor(state => color, block));
    }
}
