using System;
using Arc.Api.Brigadier.Arguments;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Brigadier.Context;
using Arc.Api.Command;
using ArcTwilightForest.Terrain;
using ConsolesForever.Server.Commands;

namespace ArcTwilightForest.Commands;

internal static class LandmarkArgument
{
    private const string Name = "structure";

    internal static RequiredArgumentBuilder<CommandSource, string> Build(
        Func<CommandContext<CommandSource>, Landmark, int> run) =>
        CommandManager.Argument(Name, StringArgumentType.Word())
            .Suggests((context, builder) => CommandManager.SuggestMatching(LandmarkNames.All, builder))
            .Executes(context => LandmarkNames.TryFind(StringArgumentType.GetString(context, Name), out Landmark kind)
                ? run(context, kind)
                : Reply.Refuse(context.GetSource(), "commands.tffeature.none_nearby"));
}
