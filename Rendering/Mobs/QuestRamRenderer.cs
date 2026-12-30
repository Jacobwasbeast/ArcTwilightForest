using ConsolesForever.Client.Renderer.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class QuestRamRenderer : ForestMobRenderer
{
    private const float Shadow = 1.0f;

    internal QuestRamRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new QuestRamModel(), Shadow,
        new MobTextures("questram")) =>
        AddLayer(new GlowingLinesLayer(this, MobTextures.Find("questram_lines")));
}
