using Arc;
using ArcTwilightForest.Maps;
using ConsolesForever.Levels.Storage;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(MapDecorationType))]
public static class LandmarkIconHooks
{
    [Inject("ByIcon", At.Head)]
    public static void Finding(byte icon, ref CallbackInfo ci, ref MapDecorationType result)
    {
        if (LandmarkMarks.Find(icon) is not { } landmark)
            return;
        result = landmark;
        ci.Cancel();
    }
}
