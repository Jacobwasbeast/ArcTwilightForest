using ArcTwilightForest.Terrain;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;

namespace ArcTwilightForest.Sounds;

internal static class ForestMusic
{
    internal const string Name = "twilightforest:music.twilightforest.twilight_forest";
    private const string Menu = "music.menu";
    private const string OtherWorld = "music.nether.";
    private const string Dragon = "music.dragon";
    private const string End = "music.end";

    internal static bool IsFitting(string planned)
    {
        if (planned is Menu or Dragon or End || planned.StartsWith(OtherWorld, System.StringComparison.Ordinal))
            return false;
        foreach (MultiplayerLocalPlayer player in Minecraft.GetInstance().LocalPlayers)
        {
            if (player?.Level?.Dimension is TwilightDimension)
                return true;
        }

        return false;
    }
}
