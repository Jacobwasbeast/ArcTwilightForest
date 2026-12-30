namespace ArcTwilightForest.Landmarks.LichTowers;

internal static class TowerLoot
{
    internal const string Foyer = Folder + "tower_foyer";
    internal const string Room = Folder + "tower_room";

    private const string Folder = "chests/";
    internal const string Jar = "jar";

    internal static string Get(string label) => Folder + "tower_" + (label == Jar ? "jars" : label);
}
