using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcTwilightForest.Candles;

internal sealed class CandleColour
{
    private CandleColour(int index, string prefix, string title, MaterialColor mapColor)
    {
        Index = index;
        Name = prefix + "candle";
        Title = title;
        MapColor = mapColor;
        Candle = new CandleBlock(this);
        Ominous = new OminousCandleBlock(this);
    }

    internal static CandleColour[] All { get; } =
    {
        new(0, "", "Plain", MaterialColor.Sand),
        new(1, "white_", "White", MaterialColor.Snow),
        new(2, "light_gray_", "Light Gray", MaterialColor.ColorSilver),
        new(3, "gray_", "Gray", MaterialColor.ColorGrey),
        new(4, "black_", "Black", MaterialColor.ColorBlack),
        new(5, "red_", "Red", MaterialColor.ColorRed),
        new(6, "orange_", "Orange", MaterialColor.ColorOrange),
        new(7, "yellow_", "Yellow", MaterialColor.ColorYellow),
        new(8, "green_", "Green", MaterialColor.ColorGreen),
        new(9, "lime_", "Lime", MaterialColor.ColorLightGreen),
        new(10, "blue_", "Blue", MaterialColor.ColorBlue),
        new(11, "cyan_", "Cyan", MaterialColor.ColorCyan),
        new(12, "light_blue_", "Light Blue", MaterialColor.ColorLightBlue),
        new(13, "purple_", "Purple", MaterialColor.ColorPurple),
        new(14, "magenta_", "Magenta", MaterialColor.ColorMagenta),
        new(15, "pink_", "Pink", MaterialColor.ColorPink),
        new(16, "brown_", "Brown", MaterialColor.ColorBrown)
    };

    internal int Index { get; }
    internal string Name { get; }
    internal string Title { get; }
    internal MaterialColor MapColor { get; }
    internal CandleBlock Candle { get; }
    internal OminousCandleBlock Ominous { get; }

    internal static CandleColour Get(int index) => index >= 0 && index < All.Length ? All[index] : All[0];

    internal static CandleColour Of(ItemInstance stack) =>
        stack.GetItem() is BlockItem { Block: CandleBlock candle } ? candle.Colour : null;

    internal ItemInstance MakeItem(int count) => new(Item.ByBlock(Candle), count, 0);
}
