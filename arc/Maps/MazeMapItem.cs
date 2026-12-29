using System.Collections.Generic;
using System.Globalization;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Levels.Storage;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Maps;

public sealed class MazeMapItem : ForestMapItem
{
    private const string HeightKey = "MazeY";
    private const string HeightText = "item.twilightforest.maze_map.y_level";
    private const int Reach = 16;
    private const int HeightReach = 3;
    private const int OffMapIcon = 16;
    private const int CoveredSeed = 231871;
    private const int CoveredStep = 31287121;

    private readonly bool _showsOres;

    internal MazeMapItem(bool showsOres) => _showsOres = showsOres;

    internal static void SetHeight(ItemInstance map, int height) => map.Tag.PutInt(HeightKey, height);

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        base.AppendHoverText(itemInstance, player, lines, advanced);
        if (advanced && itemInstance.Tag != null)
            HoverLines.AddPlain(lines, HoverLines.Fill(HeightText,
                GetHeight(itemInstance).ToString(CultureInfo.InvariantCulture)));
    }

    protected override int GetReach(Level level) => level.Dimension.IsHasCeiling() ? Reach / 2 : Reach;

    protected override void TrackHolder(ItemInstance map, MapItemSavedData data, Player player)
    {
        if (Mth.Abs(Mth.Floor(player.Y - GetHeight(map))) <= HeightReach ||
            !data.Decorations.TryGetValue(player.Id, out MapDecoration mark) || mark.GetImg() >= OffMapIcon)
            return;
        data.Decorations[player.Id] = new MapDecoration(MapDecorationType.Types[OffMapIcon + mark.GetImg()],
            (sbyte)mark.GetX(), (sbyte)mark.GetY(), (sbyte)mark.GetRot(), mark.Id, mark.Visible);
    }

    protected override byte GetPixel(ItemInstance map, Level level, MapItemSavedData data, int worldX, int worldZ,
        byte current)
    {
        if (!level.HasChunk(worldX >> 4, worldZ >> 4, false))
            return current;
        if (level.Dimension.IsHasCeiling())
            return Encode(IsDirt(worldX, worldZ) ? MaterialColor.Dirt : MaterialColor.Stone, 1);
        LevelChunk chunk = level.GetChunk(worldX >> 4, worldZ >> 4);
        int height = GetHeight(map);
        var pos = new BlockPos(worldX, height, worldZ);
        BlockState state = chunk.GetBlockState(worldX, height, worldZ);
        MaterialColor colour = state.GetMapColor(level, pos);
        int shade = 1;
        if (state.GetBlock() == Blocks.Stone || state.GetMaterial() == Material.Air)
        {
            for (int i = -HeightReach; i <= HeightReach; ++i)
            {
                BlockState near = chunk.GetBlockState(worldX, height + i, worldZ);
                if (near.GetBlock() != Blocks.Stone)
                    continue;
                state = near;
                shade = 1 + Mth.Clamp(i, -1, 1);
                break;
            }
        }

        if (_showsOres && OreColours.Get(state.GetBlock()) is { } ore)
            colour = ore;
        return Encode(colour, shade);
    }

    private static int GetHeight(ItemInstance map) => map.Tag?.GetInt(HeightKey) ?? 0;

    private static byte Encode(MaterialColor colour, int shade) => (byte)(colour.Id * 4 + shade);

    private static bool IsDirt(int x, int z)
    {
        int hash = unchecked(x + z * CoveredSeed);
        hash = unchecked(hash * hash * CoveredStep + hash * 11);
        return (hash >> 20 & 1) == 0;
    }
}
