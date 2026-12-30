using System.Collections.Generic;
using Arc.Api.Resource;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class TemplatePools
{
    private const string Folder = "template_pools/";
    private const string Extension = ".json";

    private readonly Dictionary<string, TemplatePool> _pools = new();

    internal TemplatePools(string landmark)
    {
        IResourceManager files = ResourceManagerHelper.Get(ResourceType.ServerData).GetResourceManager();
        JsonValue json = TwilightData.Read(files, TwilightRegistry.Id(Folder + landmark + Extension));
        foreach (KeyValuePair<string, JsonValue> pool in json.Members)
            _pools.Add(pool.Key, Read(pool.Value));
    }

    internal TemplatePool this[string name] => _pools[name];

    private static TemplatePool Read(JsonValue json)
    {
        var names = new string[json.Members.Count];
        var weights = new int[names.Length];
        int next = 0;
        foreach (string name in json.Members.Keys)
        {
            names[next] = name;
            weights[next++] = (int)JavaData.JsonNumber(json, name, 0.0);
        }

        return new TemplatePool(names, weights);
    }
}
