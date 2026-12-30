using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Command;
using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Server.Commands;

namespace ArcTwilightForest.Commands;

internal static class InfoCommand
{
    internal static LiteralArgumentBuilder<CommandSource> Build() =>
        CommandManager.Literal("info").Executes(context => Run(context.GetSource()));

    private static int Run(CommandSource source)
    {
        if (NearLandmark.Find(source) is not { } near)
            return Reply.Refuse(source, "commands.tffeature.none_nearby");
        Reply.Say(source, "commands.tffeature.nearest", LandmarkNames.TitleOf(near.Kind));
        Reply.Say(source, "commands.tffeature.structure.boundaries", Describe(near.Plan.Bounds));
        if (!near.Holds(source))
        {
            Reply.Say(source, "commands.tffeature.structure.outside");
            return Reply.Done;
        }

        bool isConquered = LandmarkConquests.IsConquered(source.Level, near.Center);
        Reply.Say(source, "commands.tffeature.structure.inside");
        Reply.Say(source, "commands.tffeature.structure.conquer.status", isConquered ? "true" : "false");
        ListMobs(source);
        return Reply.Done;
    }

    private static void ListMobs(CommandSource source)
    {
        var pos = new BlockPos(source.X, source.Y, source.Z);
        Reply.Say(source, "commands.tffeature.structure.spawn_list");
        if (!LandmarkAtlas.Of(source.Level).FindMobs(MobCategory.Monster, pos, out List<MobSpawnerData> mobs))
            return;
        foreach (MobSpawnerData mob in mobs)
            Reply.Say(source, "commands.tffeature.structure.spawn_info", NameOf(mob), Write(mob.Weight));
    }

    private static string NameOf(MobSpawnerData mob) =>
        MinecraftApp.Instance.GetEntityName(mob.EntityBaseClass, -1);

    private static string Describe(BoundingBox box) => "[" + string.Join(", ", Write(box.X0), Write(box.Y0),
        Write(box.Z0), Write(box.X1), Write(box.Y1), Write(box.Z1)) + "]";

    private static string Write(int value) => value.ToString(CultureInfo.InvariantCulture);
}
