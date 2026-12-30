using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcTwilightForest.Jars;
using ArcTwilightForest.Rendering.Drawing;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Jars;

internal static class JarParts
{
    private const string LidFolder = "block/lid/";
    private const float ContentsHeight = 0.4375f;
    private const float ContentsScale = 0.5f;

    private static readonly DrawnModel s_glass = new("block/mason_jar");
    private static readonly Dictionary<Item, DrawnModel> s_lids = new();

    internal static void Load(ModelLoadingContext context)
    {
        DrawnModel.Reload();
        s_glass.Request(context);
        foreach (Item lid in JarLids.All)
        {
            if (!s_lids.TryGetValue(lid, out DrawnModel model))
            {
                model = new DrawnModel(LidFolder + Item.ItemRegistry.GetKey(lid).Path);
                s_lids.Add(lid, model);
            }

            model.Request(context);
        }
    }

    internal static void Draw(Item lid)
    {
        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        if (lid != null && s_lids.TryGetValue(lid, out DrawnModel model))
            model.Draw();
        s_glass.Draw();
    }

    internal static void DrawContents(ItemInstance stored, LivingEntity holder, float degrees)
    {
        if (stored.IsEmpty())
            return;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.5f, ContentsHeight, 0.5f);
        GlStateManager.Rotatef(-degrees, 0.0f, 1.0f, 0.0f);
        GlStateManager.Scalef(ContentsScale, ContentsScale, ContentsScale);
        Minecraft.GetInstance().ItemRenderer.RenderStatic(stored, holder, TransformType.Fixed, 1.0f, false, null);
        GlStateManager.PopMatrix();
    }
}
