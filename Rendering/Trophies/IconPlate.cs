using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Trophies;

internal sealed class IconPlate
{
    private readonly ResourceLocation _texture;

    internal IconPlate(string name) => _texture = new ResourceLocation(TwilightForestMod.Id, "item/" + name);

    internal void Draw()
    {
        Minecraft.GetInstance().Textures.BindTexture(_texture);
        GlStateManager.DisableLighting();
        GlStateManager.DisableCull();
        GlStateManager.DepthMask(false);
        Tesselator tesselator = Tesselator.GetInstance();
        BufferBuilder builder = tesselator.Builder;
        builder.Begin();
        builder.VertexUV(0.0f, 0.0f, 0.0f, 0.0f, 1.0f);
        builder.VertexUV(1.0f, 0.0f, 0.0f, 1.0f, 1.0f);
        builder.VertexUV(1.0f, 1.0f, 0.0f, 1.0f, 0.0f);
        builder.VertexUV(0.0f, 1.0f, 0.0f, 0.0f, 0.0f);
        tesselator.End();
        GlStateManager.DepthMask(true);
        GlStateManager.EnableCull();
        GlStateManager.EnableLighting();
    }
}
