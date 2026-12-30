using ConsolesForever.Client.Renderer.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class MinoshroomRenderer : ForestHumanoidRenderer
{
    private const float Shadow = 0.625f;

    internal MinoshroomRenderer(EntityRenderDispatcher dispatcher)
        : base(dispatcher, new MinoshroomModel(), Shadow, "minoshroomtaur") =>
        AddLayer(new MinoshroomCapsLayer(this, (MinoshroomModel)Model));
}
