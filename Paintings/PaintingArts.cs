using System;
using System.Globalization;
using Arc.Api.Resource;
using ArcTwilightForest.Loading;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Paintings;

internal static class PaintingArts
{
    private const string Folder = "magic_paintings/";
    private const string Extension = ".json";

    private static readonly string[] s_names =
    {
        "castaway_paradise", "darkness", "lucid_lands", "music_in_the_mire", "the_hostile_paradise"
    };

    private static readonly Deferred<PaintingArt[]> s_all = new(Load);

    internal static PaintingArt[] All => s_all.Value;

    internal static int Find(string name) => Array.IndexOf(s_names, name);

    internal static float ReadNumber(JsonValue json, string key) =>
        json.Members.TryGetValue(key, out JsonValue number)
            ? float.Parse(number.Text, CultureInfo.InvariantCulture)
            : 0.0f;

    private static PaintingArt[] Load()
    {
        IResourceManager files = ResourceManagerHelper.Get(ResourceType.ServerData).GetResourceManager();
        var arts = new PaintingArt[s_names.Length];
        for (int i = 0; i < arts.Length; ++i)
        {
            arts[i] = new PaintingArt(s_names[i],
                TwilightData.Read(files, TwilightRegistry.Id(Folder + s_names[i] + Extension)));
        }

        return arts;
    }
}
