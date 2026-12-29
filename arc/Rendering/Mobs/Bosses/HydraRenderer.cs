using ArcTwilightForest.Mobs.Bosses.HydraLair;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class HydraRenderer : ForestMobRenderer
{
    private const float Shadow = 4.0f;
    private const float ModelTop = -1.501f;
    private const float HalfTurn = 180.0f;
    private const float FallTicks = 20.0f;
    private const float FallSpeed = 1.6f;
    private const float FallTurn = 90.0f;
    private const float HurtOpacity = 0.3f;
    private const double NameLift = 0.5;
    private const int NameRange = 64;

    private readonly HydraHeadModel _head = new();
    private readonly HydraNeckModel _neck = new();

    internal HydraRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new HydraModel(), Shadow,
        new MobTextures("hydra4"))
    {
    }

    public override float GetFlipDegrees(LivingEntity entity) => 0.0f;

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        base.Render(entity, x, y, z, yaw, partialTick);
        var hydra = (Hydra)entity;
        BindTexture(hydra);
        bool isTinted = SetupOverlayColor(hydra, partialTick);
        foreach (HydraHead head in hydra.AllHeads)
        {
            bool isDying = !isTinted && head.State == HeadState.Dying;
            if (isDying)
                C4JRender.Instance.StateSetLerpColour(1.0f, 0.0f, 0.0f, HurtOpacity);
            RenderHead(hydra, head, x, y, z, partialTick);
            if (isDying)
                TeardownOverlayColor();
        }

        if (isTinted)
            TeardownOverlayColor();
        foreach (HydraHead head in hydra.AllHeads)
            RenderName(hydra, head, x, y, z, partialTick);
    }

    private void RenderHead(Hydra hydra, HydraHead head, double x, double y, double z, float partialTick)
    {
        HydraPart skull = head.Skull;
        if (skull.IsActive)
        {
            Begin(hydra, skull, x, y, z, partialTick);
            _head.Draw(HalfTurn + Mth.Lerp(skull.YRotO, skull.YRot, partialTick),
                Mth.Lerp(skull.XRotO, skull.XRot, partialTick), Mth.Lerp(head.OldMouth, head.Mouth, partialTick));
            GlStateManager.PopMatrix();
        }

        foreach (HydraPart neck in head.Neck)
        {
            if (!neck.IsActive)
                continue;
            Begin(hydra, neck, x, y, z, partialTick);
            _neck.Draw(HalfTurn + Mth.Lerp(neck.YRotO, neck.YRot, partialTick), neck.XRot);
            GlStateManager.PopMatrix();
        }
    }

    private static void Begin(Hydra hydra, HydraPart part, double x, double y, double z, float partialTick)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)(x + Way(part.Xo, part.X, partialTick) - Way(hydra.Xo, hydra.X, partialTick)),
            (float)(y + Way(part.Yo, part.Y, partialTick) - Way(hydra.Yo, hydra.Y, partialTick)),
            (float)(z + Way(part.Zo, part.Z, partialTick) - Way(hydra.Zo, hydra.Z, partialTick)));
        if (part is HydraFlesh flesh && flesh.Head.Skull == part && part.DoomTime > 0)
        {
            float fall = Mth.Sqrt((part.DoomTime + partialTick - 1.0f) / FallTicks * FallSpeed);
            GlStateManager.Rotatef(System.Math.Min(fall, 1.0f) * FallTurn, 0.0f, 0.0f, 1.0f);
        }

        GlStateManager.EnableRescaleNormal();
        GlStateManager.Scalef(-1.0f, -1.0f, 1.0f);
        GlStateManager.Translatef(0.0f, ModelTop, 0.0f);
    }

    private void RenderName(Hydra hydra, HydraHead head, double x, double y, double z, float partialTick)
    {
        string name = head.Skull.IsActive ? hydra.GetHeadName(head) : "";
        if (name.Length == 0)
            return;
        HydraPart skull = head.Skull;
        RenderNameTag(skull, name, x + skull.X - hydra.X, y + skull.Y - hydra.Y + NameLift, z + skull.Z - hydra.Z,
            NameRange, -1);
    }

    private static double Way(double from, double to, float partialTick) => from + (to - from) * partialTick;
}
