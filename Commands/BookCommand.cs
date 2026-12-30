using Arc.Api.Brigadier.Builder;
using Arc.Api.Command;
using ArcTwilightForest.Progression;
using ArcTwilightForest.Terrain;
using ConsolesForever.Server.Commands;

namespace ArcTwilightForest.Commands;

internal static class BookCommand
{
    internal static LiteralArgumentBuilder<CommandSource> Build() =>
        CommandManager.Literal("genbook").Executes(context => GiveAll(context.GetSource()))
            .Then(LandmarkArgument.Build((context, kind) => Give(context.GetSource(), kind)));

    private static int GiveAll(CommandSource source)
    {
        if (source.Player == null)
            return Reply.Refuse(source, Reply.PlayerNeeded);
        foreach (string name in LandmarkNames.All)
        {
            if (LandmarkNames.TryFind(name, out Landmark kind) && LandmarkLock.TryGet(kind, out LandmarkLock found))
                Handing.Give(source.Player, found.Scout.MakeBook());
        }

        return Reply.Done;
    }

    private static int Give(CommandSource source, Landmark kind)
    {
        if (source.Player == null)
            return Reply.Refuse(source, Reply.PlayerNeeded);
        if (!LandmarkLock.TryGet(kind, out LandmarkLock found))
            found = LandmarkLock.Get(Landmark.FinalCastle);
        Handing.Give(source.Player, found.Scout.MakeBook());
        return Reply.Done;
    }
}
