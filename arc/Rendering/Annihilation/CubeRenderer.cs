using ArcTwilightForest.Rendering.Mobs;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Annihilation;

internal sealed class CubeRenderer : EntityRenderer
{
    private const float ModelScale = 0.0625f;
    private const float TurnPerTick = 11.0f;

    private static readonly ResourceLocation s_texture = MobTextures.Find("cubeofannihilation");

    private readonly CubeModel _model = new();
    private readonly float _size;
    private readonly float _lift;

    internal CubeRenderer(EntityRenderDispatcher dispatcher, float size, float lift) : base(dispatcher)
    {
        _size = size;
        _lift = lift;
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        BindTexture(s_texture);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y + _lift, (float)z);
        GlStateManager.Rotatef(Mth.WrapDegrees((entity.TickCount + partialTick) * TurnPerTick), 0.0f, 1.0f, 0.0f);
        GlStateManager.Scalef(-_size, -_size, _size);
        _model.Draw(ModelScale);
        GlStateManager.PopMatrix();
        base.Render(entity, x, y, z, yaw, partialTick);
    }
}
