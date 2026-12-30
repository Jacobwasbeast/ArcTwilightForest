using Arc.Api.Brigadier.Builder;
using Arc.Api.Command;
using ArcTwilightForest.Terrain;
using ConsolesForever.Server.Commands;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Commands;

internal static class ConquerCommand
{
    internal static LiteralArgumentBuilder<CommandSource> Build(string name, bool isConquered) =>
        CommandManager.Literal(name).Executes(context => Run(context.GetSource(), isConquered));

    private static int Run(CommandSource source, bool isConquered)
    {
        if (source.Level is not ServerLevel level || NearLandmark.Find(source) is not { } near || !near.Holds(source))
            return Reply.Refuse(source, "commands.tffeature.structure.required");
        Reply.Say(source, "commands.tffeature.structure.conquer.update",
            LandmarkConquests.IsConquered(level, near.Center) ? "true" : "false", isConquered ? "true" : "false");
        LandmarkConquests.Set(level, near.Center, isConquered);
        return Reply.Done;
    }
}
