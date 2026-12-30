using ArcTwilightForest.Terrain;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Maps;

public sealed class BlankMagicMapItem : BlankMapItem
{
    private const string FailText = "misc.twilightforest.magic_map_fail";
    private const int MapWidth = 2048;

    protected override bool CanChart(Level level, Player player)
    {
        if (level.Dimension is TwilightDimension)
            return true;
        if (level.IsClientSide)
            player.DisplayClientMessage(L10N.GetString(FailText), true);
        return false;
    }

    protected override bool TryChart(Level level, Player player, out ItemInstance map) =>
        TwilightMaps.MagicMap.TryCreate(level, FindMiddle(player.X), FindMiddle(player.Z), MagicMapItem.Scale,
            out map);

    private static int FindMiddle(double position) =>
        Mth.Floor(position / MapWidth) * MapWidth + MapWidth / 2;
}
