using System.Globalization;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Command;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Server.Commands;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Commands;

internal static class CenterCommand
{
    internal static LiteralArgumentBuilder<CommandSource> Build() =>
        CommandManager.Literal("center").Executes(context => Run(context.GetSource()));

    private static int Run(CommandSource source)
    {
        int chunkX = Mth.Floor(source.X) >> 4;
        int chunkZ = Mth.Floor(source.Z) >> 4;
        if (source.Level.Dimension is not TwilightDimension)
            return Reply.Refuse(source, "commands.tffeature.none_nearby");
        BlockPos center = LandmarkGrid.GetNearestCenter(chunkX, chunkZ);
        Landmark kind = LandmarkPicker.Pick(source.Level, center.X >> 4, center.Z >> 4);
        Reply.Say(source, "commands.tffeature.nearest", LandmarkNames.TitleOf(kind));
        Reply.Say(source, "commands.tffeature.center", center.X.ToString(CultureInfo.InvariantCulture) + ", " +
                                                       center.Z.ToString(CultureInfo.InvariantCulture));
        Reply.Say(source, "commands.tffeature.chunk",
            center.X >> 4 == chunkX && center.Z >> 4 == chunkZ ? "true" : "false");
        return Reply.Done;
    }
}
