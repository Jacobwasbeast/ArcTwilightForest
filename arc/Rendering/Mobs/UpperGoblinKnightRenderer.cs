using ArcTwilightForest.Mobs.Monsters.Goblins;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class UpperGoblinKnightRenderer : ForestHumanoidRenderer
{
    private const float Shadow = 0.625f;

    private static readonly SwingCurve s_lean = new(30.0f, -45.0f);

    internal UpperGoblinKnightRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher,
        new UpperGoblinKnightModel(), Shadow, "doublegoblin")
    {
    }

    public override void SetupRotations(LivingEntity entity, float ageInTicks, float rotationYaw, float partialTicks)
    {
        base.SetupRotations(entity, ageInTicks, rotationYaw, partialTicks);
        var knight = (UpperGoblinKnight)entity;
        if (knight.IsSpearing)
            GlStateManager.Rotatef(s_lean.Get(UpperGoblinKnight.SpearLength - knight.SpearTicks + partialTicks), 1.0f,
                0.0f, 0.0f);
    }
}
