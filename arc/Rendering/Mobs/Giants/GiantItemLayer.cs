using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Giants;

internal sealed class GiantItemLayer : ItemInHandLayer
{
    private const float Size = 0.25f;

    internal GiantItemLayer(LivingEntityRenderer renderer) : base(renderer)
    {
    }

    public override void TranslateToHand(HumanoidArm arm)
    {
        base.TranslateToHand(arm);
        GlStateManager.Scalef(Size, Size, Size);
    }
}
