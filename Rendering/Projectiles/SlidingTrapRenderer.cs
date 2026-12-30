using ArcTwilightForest.Rendering.Drawing;
using ArcTwilightForest.Sliders;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Projectiles;

internal sealed class SlidingTrapRenderer : EntityRenderer
{
    private const float Middle = 0.5f;
    private const float TurnPerTick = 60.0f;

    internal SlidingTrapRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        BlockState state = ((SlidingTrap)entity).Block;
        if (state.GetBlock() != TwilightSliders.Slider)
            return;
        DirectionAxis axis = state.GetValue(SliderBlock.Axis);
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y + Middle, (float)z);
        GlStateManager.Rotatef(Mth.WrapDegrees((entity.TickCount + partialTick) * TurnPerTick),
            axis == DirectionAxis.X ? 1.0f : 0.0f, axis == DirectionAxis.Y ? 1.0f : 0.0f,
            axis == DirectionAxis.Z ? 1.0f : 0.0f);
        GlStateManager.Translatef(0.0f, -Middle, 0.0f);
        LooseBlock.Draw(entity, state);
        GlStateManager.PopMatrix();
        base.Render(entity, x, y, z, yaw, partialTick);
    }
}
