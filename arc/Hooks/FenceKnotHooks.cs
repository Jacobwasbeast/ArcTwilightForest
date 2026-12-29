using Arc;
using ArcTwilightForest.Ironwork;
using ConsolesForever.Entities.Decoration;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LeashFenceKnotEntity))]
public static class FenceKnotHooks
{
    [Inject("Survives", At.Return)]
    public static void Checking(LeashFenceKnotEntity self, ref CallbackInfo ci, ref bool result)
    {
        result |= TwilightIronwork.Fence.HasPost(self.Level, self.Pos);
    }
}
