using System;
using ArcTwilightForest.Loading;
using ConsolesForever.Client;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Scepters;

internal sealed class CrownModel : Model
{
    private const int TextureSize = 64;
    private const float Scale = 0.0625f;
    private const float Grow = 0.5f;
    private const float WornScale = 1.05f;
    private const float IconPitch = 30.0f;
    private const float IconYaw = 45.0f;

    private static readonly ResourceLocation s_texture = new(TwilightForestMod.Id, "entity/twilightlich64");
    private static readonly Deferred<CrownModel> s_crown = new(() => new CrownModel());

    private readonly ModelPart _crown;

    private CrownModel()
    {
        TexWidth = TextureSize;
        TexHeight = TextureSize;
        _crown = new ModelPart(this, 32, 0);
        _crown.AddBox(-4.0f, -12.0f, -4.0f, 8, 8, 8, Grow);
    }

    internal static void DrawItem(ItemRenderer renderer, ItemInstance stack, LivingEntity holder,
        TransformType transform, float alpha, bool leftHand)
    {
        Minecraft minecraft = Minecraft.GetInstance();
        GlStateManager.PushMatrix();
        GlStateManager.Scalef(1.0f, -1.0f, -1.0f);
        if (transform == TransformType.GUI)
        {
            GlStateManager.Translatef(0.5f, -0.1f, 0.0f);
            GlStateManager.Rotatef(IconPitch, 1.0f, 0.0f, 0.0f);
            GlStateManager.Rotatef(IconYaw, 0.0f, 1.0f, 0.0f);
        }
        else
        {
            GlStateManager.Translatef(0.5f, 0.0f, -0.5f);
            GlStateManager.Scalef(WornScale, WornScale, WornScale);
        }

        minecraft.Textures.BindTexture(s_texture);
        GlStateManager.DisableCull();
        s_crown.Value._crown.Render(Scale, true, false);
        GlStateManager.EnableCull();
        minecraft.Textures.BindTexture(Textures.BlocksLocation);
        GlStateManager.PopMatrix();
    }
}
