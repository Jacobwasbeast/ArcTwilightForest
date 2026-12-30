using System.Globalization;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Command;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels.Storage;
using ConsolesForever.Server.Commands;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Commands;

internal static class LocatorCommand
{
    private const int Rings = 12;
    private const byte Scale = 4;
    private const int RedCross = 20;
    private const string MarkId = "+";

    internal static LiteralArgumentBuilder<CommandSource> Build() =>
        CommandManager.Literal("map_locator")
            .Then(LandmarkArgument.Build((context, kind) => Run(context.GetSource(), kind)));

    private static int Run(CommandSource source, Landmark kind)
    {
        if (source.Player is not { } player)
            return Reply.Refuse(source, Reply.PlayerNeeded);
        if (source.Level.Dimension is not TwilightDimension || FindNearest(source, kind) is not { } center)
            return Reply.Refuse(source, "commands.tffeature.none_nearby");
        ItemInstance map = MapItem.SetupNewMap(new PlayerUID(0), source.Level,
            source.Level.Dimension.GetDimensionType().Id, center.X, center.Z, Scale, true, true);
        MapItemSavedData.AddTargetDecoration(map, center, MarkId, MapDecorationType.Types[RedCross]);
        Handing.Give(player, map);
        Reply.Say(source, "commands.tffeature.center", center.X.ToString(CultureInfo.InvariantCulture) + ", " +
                                                       center.Z.ToString(CultureInfo.InvariantCulture));
        return Reply.Done;
    }

    private static BlockPos? FindNearest(CommandSource source, Landmark kind)
    {
        int chunkX = Mth.Floor(source.X) >> 4;
        int chunkZ = Mth.Floor(source.Z) >> 4;
        BlockPos? nearest = null;
        double shortest = double.MaxValue;
        for (int x = -Rings; x <= Rings; ++x)
        for (int z = -Rings; z <= Rings; ++z)
        {
            BlockPos center = LandmarkGrid.GetNearestCenter(chunkX + x * LandmarkGrid.RegionChunks,
                chunkZ + z * LandmarkGrid.RegionChunks);
            double away = (center.X - source.X) * (center.X - source.X) + (center.Z - source.Z) * (center.Z - source.Z);
            if (away >= shortest || LandmarkPicker.Pick(source.Level, center.X >> 4, center.Z >> 4) != kind)
                continue;
            nearest = center;
            shortest = away;
        }

        return nearest;
    }
}
