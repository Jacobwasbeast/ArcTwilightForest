using System.Collections.Generic;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Paintings;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Paintings;

internal sealed class MagicPaintingRenderer : EntityRenderer
{
    private const string Folder = TwilightForestMod.Id + ":textures/magic_paintings/";
    private const float PixelScale = 0.0625f;
    private const int Tile = 16;
    private const float Depth = 0.5f;
    private const float EvenShade = 0.74f;
    private const float BrightLight = 240.0f;
    private const int LightWidth = 65536;
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const float HalfTurn = 180.0f;
    private const float BackTile = 0.25f;
    private const float BackEdge = BackTile * PixelScale;

    private static readonly ResourceLocation s_back = new(Folder + "back.png");

    private readonly Dictionary<PaintingLayer, ResourceLocation> _textures = new();

    private MagicPaintingRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
        foreach (PaintingArt art in PaintingArts.All)
        foreach (PaintingLayer layer in art.Layers)
            _textures[layer] = new ResourceLocation(Folder + art.Name + "/" + layer.Name + ".png");
    }

    internal static void Register() =>
        EntityRendererRegistry.Instance.Register(TwilightPaintings.EntityType,
            (dispatcher, context) => new MagicPaintingRenderer(dispatcher));

    public override ResourceLocation GetTextureLocation(Entity entity) => s_back;

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        ++HangingEntity.HangingEntityRenderCount;
        var painting = (MagicPaintingEntity)entity;
        PaintingArt art = painting.Art;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        GlStateManager.Rotatef(HalfTurn - yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Scalef(PixelScale, PixelScale, PixelScale);
        GlStateManager.EnableRescaleNormal();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        Minecraft.GetInstance().Textures.BindTexture(s_back);
        DrawBack(painting, art);
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        var viewer = new PaintingViewer(Minecraft.GetInstance().Player, painting, partialTick);
        foreach (PaintingLayer layer in art.Layers)
            DrawLayer(painting, art, layer, viewer);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.DisableBlend();
        GlStateManager.DisableRescaleNormal();
        GlStateManager.PopMatrix();
        base.Render(entity, x, y, z, yaw, partialTick);
    }

    private void DrawLayer(MagicPaintingEntity painting, PaintingArt art, PaintingLayer layer, PaintingViewer viewer)
    {
        float opacity = viewer.GetOpacity(layer.Fade);
        if (opacity <= 0.0f)
            return;
        float shade = layer.IsEvenlyLit ? EvenShade : 1.0f;
        if (layer.IsEvenlyLit)
            GlStateManager.DisableLighting();
        GlStateManager.Color4f(shade, shade, shade, opacity);
        Minecraft.GetInstance().Textures.BindTexture(_textures[layer]);
        float left = FindDrift(art.Width, layer.Width, out float sideRoom) ? viewer.DriftSideways(layer, sideRoom) : 0;
        float top = FindDrift(art.Height, layer.Height, out float upRoom) ? viewer.DriftUp(layer, upRoom) : 0;
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        for (int column = 0; column < art.Width; column += Tile)
        for (int row = 0; row < art.Height; row += Tile)
        {
            float x = column - art.Width * 0.5f;
            float y = row - art.Height * 0.5f;
            if (layer.IsBright)
                GlStateManager.MultiTexCoord2f(BrightLight, BrightLight);
            else
                SetLight(painting, x, y);
            float right = left + (float)(art.Width - column) / layer.Width;
            float bottom = top + (float)(art.Height - row) / layer.Height;
            float acrossU = (float)Tile / layer.Width;
            float acrossV = (float)Tile / layer.Height;
            builder.Begin();
            builder.SetNormal(0.0f, 0.0f, -1.0f);
            builder.VertexUV(x + Tile, y, -Depth, right - acrossU, bottom);
            builder.VertexUV(x, y, -Depth, right, bottom);
            builder.VertexUV(x, y + Tile, -Depth, right, bottom - acrossV);
            builder.VertexUV(x + Tile, y + Tile, -Depth, right - acrossU, bottom - acrossV);
            builder.End();
        }

        if (layer.IsEvenlyLit)
            GlStateManager.EnableLighting();
    }

    private static bool FindDrift(int shown, int whole, out float room)
    {
        room = (whole - shown) * 0.5f / whole;
        return room > 0.0f;
    }

    private void DrawBack(MagicPaintingEntity painting, PaintingArt art)
    {
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        for (int column = 0; column < art.Width; column += Tile)
        for (int row = 0; row < art.Height; row += Tile)
        {
            float x0 = column - art.Width * 0.5f;
            float y0 = row - art.Height * 0.5f;
            float x1 = x0 + Tile;
            float y1 = y0 + Tile;
            float u0 = PickTile(column == 0, column + Tile == art.Width);
            float v0 = PickTile(row + Tile == art.Height, row == 0);
            float u1 = u0 + BackTile;
            float v1 = v0 + BackTile;
            SetLight(painting, x0, y0);
            builder.Begin();
            builder.SetNormal(0.0f, 0.0f, 1.0f);
            builder.VertexUV(x1, y1, Depth, u1, v0);
            builder.VertexUV(x0, y1, Depth, u0, v0);
            builder.VertexUV(x0, y0, Depth, u0, v1);
            builder.VertexUV(x1, y0, Depth, u1, v1);
            builder.SetNormal(0.0f, 1.0f, 0.0f);
            builder.VertexUV(x1, y1, -Depth, u1, v0);
            builder.VertexUV(x0, y1, -Depth, u0, v0);
            builder.VertexUV(x0, y1, Depth, u0, v0 + BackEdge);
            builder.VertexUV(x1, y1, Depth, u1, v0 + BackEdge);
            builder.SetNormal(0.0f, -1.0f, 0.0f);
            builder.VertexUV(x1, y0, Depth, u1, v1 - BackEdge);
            builder.VertexUV(x0, y0, Depth, u0, v1 - BackEdge);
            builder.VertexUV(x0, y0, -Depth, u0, v1);
            builder.VertexUV(x1, y0, -Depth, u1, v1);
            builder.SetNormal(-1.0f, 0.0f, 0.0f);
            builder.VertexUV(x1, y1, Depth, u1 - BackEdge, v0);
            builder.VertexUV(x1, y0, Depth, u1 - BackEdge, v1);
            builder.VertexUV(x1, y0, -Depth, u1, v1);
            builder.VertexUV(x1, y1, -Depth, u1, v0);
            builder.SetNormal(1.0f, 0.0f, 0.0f);
            builder.VertexUV(x0, y1, -Depth, u0, v0);
            builder.VertexUV(x0, y0, -Depth, u0, v1);
            builder.VertexUV(x0, y0, Depth, u0 + BackEdge, v1);
            builder.VertexUV(x0, y1, Depth, u0 + BackEdge, v0);
            builder.End();
        }
    }

    private static float PickTile(bool isFirst, bool isLast)
    {
        int tile = isFirst ? isLast ? 3 : 0 : isLast ? 2 : 1;
        return tile * BackTile;
    }

    private void SetLight(MagicPaintingEntity painting, float left, float bottom)
    {
        float side = (left + Tile * 0.5f) * PixelScale;
        Direction along = painting.Direction.GetClockWise();
        var pos = new BlockPos(Mth.Floor(painting.X + along.StepX * side),
            Mth.Floor(painting.Y + (bottom + Tile * 0.5f) * PixelScale), Mth.Floor(painting.Z + along.StepZ * side));
        int light = Dispatcher.Level.GetLightColor(pos, 0, -1);
        GlStateManager.MultiTexCoord2f(light % LightWidth, light / LightWidth);
    }
}
