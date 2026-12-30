using ConsolesForever.Client.Renderer.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class SlimeBeetleRenderer : ForestMobRenderer
{
    private const float Shadow = 0.6f;

    internal SlimeBeetleRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new SlimeBeetleModel(), Shadow,
        new MobTextures("slimebeetle")) => AddLayer(new SlimeTailLayer((SlimeBeetleModel)Model));
}
