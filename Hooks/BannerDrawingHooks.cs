using Arc;
using ArcTwilightForest.Rendering.Banners;
using ConsolesForever.Client.Models.BlockEntities;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(BannerModel))]
public static class BannerDrawingHooks
{
    [Inject("Render", At.Return)]
    public static void Drawn(BannerModel self, ref CallbackInfo ci) => BannerCloth.DrawRest(self);
}
