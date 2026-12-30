using System.Globalization;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Command;
using Arc.Api.Dimension;
using ArcTwilightForest.Terrain;
using ConsolesForever.Server.Commands;

namespace ArcTwilightForest.Commands;

internal static class WarpCommand
{
    internal static LiteralArgumentBuilder<CommandSource> Build() =>
        CommandManager.Literal("tp").Executes(context => Run(context.GetSource()));

    private static int Run(CommandSource source)
    {
        if (source.Player is not { } player)
            return Reply.Refuse(source, "commands.tffeature.teleport.player_only");
        if (ArcDimensions.GetWorld(TwilightWorld.Forest) is not { } forest)
            return Reply.Refuse(source, "commands.tffeature.teleport.dimension_missing");
        double x = source.X;
        double z = source.Z;
        double y = source.Y / source.Level.GetMaxBuildHeight() * forest.GetMaxBuildHeight();
        ArcDimensions.Teleport(player, forest, new TeleportTarget(x, y, z, player.YRot, player.XRot));
        Reply.Say(source, "commands.tffeature.teleport.success", Write(x), Write(y), Write(z));
        return Reply.Done;
    }

    private static string Write(double value) => value.ToString("0.0", CultureInfo.InvariantCulture);
}
