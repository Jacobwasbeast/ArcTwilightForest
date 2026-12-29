using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class MosquitoSwarmRenderer : ForestMobRenderer
{
    internal MosquitoSwarmRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new MosquitoSwarmModel(),
        0.0f, new MobTextures("mosquitoswarm"))
    {
    }

    public override float GetFlipDegrees(LivingEntity entity) => 0.0f;
}
