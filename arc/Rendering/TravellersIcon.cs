using System;
using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ArcTwilightForest.Travellers;
using ConsolesForever.Client;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering;

internal sealed class TravellersIcon : JavaBakedModel
{
    internal const string Prefix = "item/travellers_";

    private const string LayerFolder = "item/travellers_modifiers/";
    private const string BrokenFolder = "broken/";
    private const string GlovesLayer = "gloves";
    private const float Depth = 0.0625f;
    private const float FaceOffset = 0.46875f;
    private const float HalfTurn = 180.0f;

    private readonly TextureAtlasSprite _brokenBase;
    private readonly TextureAtlasSprite[] _layers;
    private readonly TextureAtlasSprite[] _brokenLayers;
    private readonly TextureAtlasSprite _gloves;
    private readonly TextureAtlasSprite _brokenGloves;

    private TravellersIcon(ModelLoadingContext context, IIconRegister atlas, JavaBakedModel model, string piece)
    {
        Sprite = model.Sprite;
        Particle = model.Particle;
        Display = MakeDisplay();
        string folder = LayerFolder + piece + "/";
        _brokenBase = Find(context, atlas, Prefix + piece + "_broken");
        _layers = FindLayers(context, atlas, folder);
        _brokenLayers = FindLayers(context, atlas, folder + BrokenFolder);
        _gloves = Find(context, atlas, folder + GlovesLayer);
        _brokenGloves = Find(context, atlas, folder + BrokenFolder + GlovesLayer);
    }

    public override bool HasItemGeometry => true;

    internal static JavaBakedModel Wrap(ModelLoadingContext context, IIconRegister atlas, JavaBakedModel model,
        string path)
    {
        string piece = path[Prefix.Length..];
        return context.Resources.ContainsResource(ArtOf(Prefix + piece + "_broken"))
            ? new TravellersIcon(context, atlas, model, piece)
            : model;
    }

    public override void RenderItem(ItemRenderer renderer, ItemInstance stack, LivingEntity holder,
        TransformType transform, float alpha, bool leftHand)
    {
        Minecraft minecraft = Minecraft.GetInstance();
        minecraft.Textures.BindTexture(
            minecraft.Textures.GetTextureLocation(ItemIcons.Get(stack.GetItem()).GetIconType()));
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, alpha);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(1.0f, 0.0f, FaceOffset);
        GlStateManager.Rotatef(HalfTurn, 0.0f, 1.0f, 0.0f);
        ItemRenderMode mode = transform == TransformType.GUI ? ItemRenderMode.Flat : ItemRenderMode.ItemRenderMode3D;
        bool isBroken = TravellersItem.IsBroken(stack);
        Draw(isBroken ? _brokenBase : Sprite, mode);
        TextureAtlasSprite[] layers = isBroken ? _brokenLayers : _layers;
        for (int i = 0; i < layers.Length; ++i)
            if (Upgrades.All[i].IsOn(stack))
                Draw(layers[i], mode);
        if (VestGloves.AreShown(stack))
            Draw(isBroken ? _brokenGloves : _gloves, mode);
        GlStateManager.PopMatrix();
    }

    private static void Draw(TextureAtlasSprite sprite, ItemRenderMode mode)
    {
        if (sprite == null)
            return;
        Minecraft.GetInstance().ItemInHandRenderer.RenderItem3D(Tesselator.GetInstance(), (float)sprite.GetU0(false),
            (float)sprite.GetV0(false), (float)sprite.GetU1(false), (float)sprite.GetV1(false),
            (int)sprite.GetSourceWidth(), (int)sprite.GetSourceHeight(), Depth, mode);
    }

    private static ItemTransforms MakeDisplay()
    {
        var upright = new Vector3f(0.0f, 0.0f, 0.0f);
        var full = new Vector3f(1.0f, 1.0f, 1.0f);
        return new ItemTransforms(ItemTransforms.GetDefaultTransforms())
        {
            Gui = new ItemTransform(upright, upright, full, false),
            Fixed = new ItemTransform(new Vector3f(0.0f, HalfTurn, 0.0f), upright, full, false)
        };
    }

    private static TextureAtlasSprite[] FindLayers(ModelLoadingContext context, IIconRegister atlas, string folder)
    {
        var layers = new TextureAtlasSprite[Upgrades.All.Length];
        for (int i = 0; i < layers.Length; ++i)
            layers[i] = Find(context, atlas, folder + Upgrades.All[i].Name);
        return layers;
    }

    private static TextureAtlasSprite Find(ModelLoadingContext context, IIconRegister atlas, string path) =>
        context.Resources.ContainsResource(ArtOf(path))
            ? atlas.RegisterIcon(TwilightForestMod.Id + ":" + path)
            : null;

    private static Identifier ArtOf(string path) => new(TwilightForestMod.Id, "textures/" + path + ".png");
}
