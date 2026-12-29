using ArcTwilightForest.Building;
using ArcTwilightForest.Castle;

namespace ArcTwilightForest.Rendering;

internal static class RuneTints
{
    private const int Pink = 0xFF00FF;
    private const int Yellow = 0xFFFF00;
    private const int Blue = 0x00FFFF;
    private const int Violet = 0x4B0082;

    internal static void Register()
    {
        BlockTints.Register(Pink, TwilightMasonry.PinkRunes, TwilightCastle.PinkDoor);
        BlockTints.Register(Yellow, TwilightMasonry.YellowRunes, TwilightCastle.YellowDoor);
        BlockTints.Register(Blue, TwilightMasonry.BlueRunes, TwilightCastle.BlueDoor);
        BlockTints.Register(Violet, TwilightMasonry.VioletRunes, TwilightCastle.VioletDoor);
    }
}
