using ArcTwilightForest.Fields;

namespace ArcTwilightForest.Rendering;

internal static class FieldTints
{
    private const int Violet = 0x5C1074;
    private const int Pink = 0xFA057E;
    private const int Orange = 0xFF5B02;
    private const int Green = 0x89E701;
    private const int Blue = 0x0DDEFF;

    internal static void Register()
    {
        BlockTints.Register(Violet, TwilightFields.Violet);
        BlockTints.Register(Pink, TwilightFields.Pink);
        BlockTints.Register(Orange, TwilightFields.Orange);
        BlockTints.Register(Green, TwilightFields.Green);
        BlockTints.Register(Blue, TwilightFields.Blue);
    }
}
