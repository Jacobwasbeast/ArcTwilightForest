using Arc;
using ArcTwilightForest.Banners;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Menus;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LoomMenu))]
public static class LoomPatternHooks
{
    [Inject("PatternIndex", At.Head)]
    public static void Finding(BannerPattern pattern, ref CallbackInfo ci, ref int result)
    {
        if (pattern is not ForestPattern)
            return;
        result = LoomMenu.Patterns.IndexOf(pattern);
        ci.Cancel();
    }
}
