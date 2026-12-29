using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Maps;

public sealed class BlankMazeMapItem : BlankMapItem
{
    private const int MapWidth = 128;

    private readonly bool _showsOres;

    internal BlankMazeMapItem(bool showsOres) => _showsOres = showsOres;

    protected override bool TryChart(Level level, Player player, out ItemInstance map)
    {
        BlockPos middle = FindMiddle(level, new BlockPos(player.X, player.Y, player.Z));
        MazeMapItem item = _showsOres ? TwilightMaps.OreMap : TwilightMaps.MazeMap;
        if (!item.TryCreate(level, middle.X, middle.Z, 0, out map))
            return false;
        MazeMapItem.SetHeight(map, middle.Y);
        return true;
    }

    private static BlockPos FindMiddle(Level level, BlockPos pos)
    {
        if (level.Dimension is TwilightDimension &&
            LandmarkPicker.Pick(level, pos.X >> 4, pos.Z >> 4) == Landmark.Labyrinth)
        {
            BlockPos center = LandmarkGrid.GetNearestCenter(pos.X >> 4, pos.Z >> 4);
            return new BlockPos(center.X, pos.Y, center.Z);
        }

        return new BlockPos(RoundToMap(pos.X), pos.Y, RoundToMap(pos.Z));
    }

    private static int RoundToMap(int position) =>
        Mth.Floor((position + MapWidth / 2) / (double)MapWidth) * MapWidth;
}
