using ConsolesForever.Items.Materials;

namespace ArcTwilightForest.Records;

internal static class TwilightRecords
{
    private static readonly string[] s_names =
    {
        "thread", "findings", "radiance", "steps", "motion", "wayfarer", "home", "maker", "superstitious"
    };

    internal static void Register()
    {
        foreach (string name in s_names)
            TwilightRegistry.AddItem("music_disc_" + name,
                new RecordItem(name, "jukebox_song." + TwilightForestMod.Id + "." + FindSong(name),
                    TwilightRegistry.AddSound("music_disc." + TwilightForestMod.Id + "." + name)),
                TwilightShelves.Items);
    }

    private static string FindSong(string name) => name == "wayfarer" ? "warfarer" : name;
}
