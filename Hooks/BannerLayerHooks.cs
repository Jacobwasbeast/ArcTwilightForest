using System.Collections.Generic;
using Arc;
using ArcTwilightForest.Rendering.Banners;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(BannerRenderer))]
public static class BannerLayerHooks
{
    [Inject("SetupLayeredParams", At.Head)]
    public static void Layering(ref List<BannerPattern> patterns, List<DyeColor> colors, bool layered,
        ref CallbackInfo ci) =>
        BannerCloth.Split(ref patterns, colors);
}
