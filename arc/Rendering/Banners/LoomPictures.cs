using System.Collections.Generic;
using ArcTwilightForest.Banners;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;

namespace ArcTwilightForest.Rendering.Banners;

internal static class LoomPictures
{
    private static readonly Dictionary<ForestPattern, MenuTexture> s_loaded = new();

    internal static MenuTexture Get(LoomMenuScene scene, ForestPattern pattern)
    {
        if (s_loaded.TryGetValue(pattern, out MenuTexture texture))
            return texture;
        texture = new MenuTexture();
        scene.LoadJavaTexture(texture, BannerCloth.Folder + pattern.Filename);
        s_loaded[pattern] = texture;
        return texture;
    }
}
