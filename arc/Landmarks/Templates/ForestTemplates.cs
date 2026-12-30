using System.Collections.Generic;
using Arc.Api.Resource;

namespace ArcTwilightForest.Landmarks.Templates;

internal static class ForestTemplates
{
    private const string Folder = "structures/";
    private const string Extension = ".nbt";

    private static readonly Dictionary<string, ForestTemplate> s_loaded = new();

    internal static ForestTemplate Get(string name)
    {
        lock (s_loaded)
        {
            if (s_loaded.TryGetValue(name, out ForestTemplate template))
                return template;
            IResourceManager files = ResourceManagerHelper.Get(ResourceType.ServerData).GetResourceManager();
            template = new ForestTemplate(files.GetResource(TwilightRegistry.Id(Folder + name + Extension)).GetBytes());
            s_loaded.Add(name, template);
            return template;
        }
    }
}
