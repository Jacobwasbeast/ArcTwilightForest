using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Maps;

internal static class OreColours
{
    private static readonly Tag<Block> s_ores = Find("c:ores");

    private static readonly (Tag<Block> Ores, MaterialColor Colour)[] s_known =
    {
        (Find("c:ores/coal"), MaterialColor.ColorBlack), (Find("c:ores/diamond"), MaterialColor.Diamond),
        (Find("c:ores/emerald"), MaterialColor.Emerald), (Find("c:ores/gold"), MaterialColor.Gold),
        (Find("c:ores/iron"), MaterialColor.TerracottaWhite), (Find("c:ores/lapis"), MaterialColor.Lapis),
        (Find("c:ores/redstone"), MaterialColor.ColorRed),
        (Find("c:ores/netherite_scrap"), MaterialColor.TerracottaBrown)
    };

    internal static MaterialColor Get(Block block)
    {
        if (!s_ores.Contains(block))
            return null;
        foreach ((Tag<Block> ores, MaterialColor colour) in s_known)
            if (ores.Contains(block))
                return colour;
        return MaterialColor.ColorPink;
    }

    private static Tag<Block> Find(string name) => TagRegistry.Block(new Identifier(name));
}
