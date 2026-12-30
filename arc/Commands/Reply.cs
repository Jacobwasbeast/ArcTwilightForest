using System;
using Arc.Api.Command;
using ArcTwilightForest.Notices;
using ConsolesForever.Server.Commands;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Commands;

internal static class Reply
{
    internal const int Done = 1;
    internal const string PlayerNeeded = "commands.tffeature.not_player";

    internal static void Say(CommandSource source, string key, params string[] words)
    {
        if (source.Player != null)
            PlayerNotice.Tell(source.Player, key, words);
        else
            source.SendFeedback(Translate(key, words), false);
    }

    internal static int Refuse(CommandSource source, string key, params string[] words)
    {
        if (source.Player != null)
            PlayerNotice.Tell(source.Player, key, words);
        else
            source.SendError(Translate(key, words));
        return 0;
    }

    private static string Translate(string key, string[] words) =>
        HoverLines.Fill(key, Array.ConvertAll(words, L10N.GetString));
}
