using Arc.Api.Client.Rendering;
using ArcTwilightForest.Mobs.Bosses;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal static class BossRendering
{
    internal static void Register()
    {
        BlockRenderLayerMap.Instance.PutBlocks(RenderLayer.GetCutout(), TwilightBosses.Naga.Spawner);
        MobRendering.Add(TwilightBosses.Naga.Mob, dispatcher => new NagaRenderer(dispatcher));
    }
}
