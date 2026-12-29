using Arc;
using ArcTwilightForest.Banners;
using ArcTwilightForest.Rendering.Banners;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LoomMenuScene))]
public static class LoomPictureHooks
{
    [Inject("PatternTexture", At.Head)]
    public static void Picking(LoomMenuScene self, BannerPattern pattern, ref CallbackInfo ci,
        ref MenuTexture result)
    {
        if (pattern is not ForestPattern forest)
            return;
        result = LoomPictures.Get(self, forest);
        ci.Cancel();
    }
}
