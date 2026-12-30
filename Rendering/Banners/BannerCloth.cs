using System;
using System.Collections.Generic;
using ArcTwilightForest.Banners;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Client;
using ConsolesForever.Client.Models.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Packs;

namespace ArcTwilightForest.Rendering.Banners;

internal static class BannerCloth
{
    internal const string Folder = "entity/banner/";

    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const int MaskStage = 1;
    private const float ColourSteps = 255.0f;

    private static readonly Dictionary<BannerPattern, ResourceLocation> s_textures = new();
    private static readonly List<BannerPattern> s_lower = new();
    private static List<BannerPattern> s_patterns;
    private static List<DyeColor> s_colours;

    internal static void Split(ref List<BannerPattern> patterns, List<DyeColor> colours)
    {
        s_patterns = null;
        int first = patterns.FindIndex(pattern => pattern is ForestPattern);
        if (first < 0)
            return;
        s_patterns = patterns;
        s_colours = colours;
        s_lower.Clear();
        for (int i = 0; i < first; ++i)
            s_lower.Add(patterns[i]);
        patterns = s_lower;
    }

    internal static void DrawRest(BannerModel model)
    {
        if (s_patterns == null)
            return;
        List<BannerPattern> patterns = s_patterns;
        s_patterns = null;
        C4JRender.Instance.TextureBind(MaskStage, -1);
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        for (int i = s_lower.Count; i < Math.Min(patterns.Count, s_colours.Count); ++i)
            DrawLayer(model, patterns[i], s_colours[i]);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.DisableBlend();
    }

    private static void DrawLayer(BannerModel model, BannerPattern pattern, DyeColor dye)
    {
        if (!s_textures.TryGetValue(pattern, out ResourceLocation texture))
        {
            texture = new ResourceLocation(Folder + pattern.Filename);
            s_textures[pattern] = texture;
        }

        Minecraft minecraft = Minecraft.GetInstance();
        uint colour = minecraft.GetColourTable().GetColour(MinecraftColour.BannerWhite + dye.BlockData);
        GlStateManager.Color4f((colour >> 16 & byte.MaxValue) / ColourSteps,
            (colour >> 8 & byte.MaxValue) / ColourSteps, (colour & byte.MaxValue) / ColourSteps, 1.0f);
        minecraft.Textures.BindTexture(texture);
        model.Render();
    }
}
