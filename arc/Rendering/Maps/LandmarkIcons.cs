using ArcTwilightForest.Maps;
using ArcTwilightForest.Terrain;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Levels.Storage;
using ConsolesForever.Packs;

namespace ArcTwilightForest.Rendering.Maps;

internal static class LandmarkIcons
{
    private const float Depth = -0.03f;
    private const float HalfWidth = 4.0f;
    private const float Nudge = 0.5f;
    private const float Middle = 64.0f;

    private static readonly ResourceLocation[] s_textures = CreateTextures();

    internal static void Draw(MapItemSavedData map)
    {
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        foreach (MapDecoration mark in map.Decorations.Values)
            if (LandmarkMarks.TryGetKind(mark, out Landmark kind))
                Draw(s_textures[(int)kind], mark.GetX() / 2.0f + Middle + Nudge, mark.GetY() / 2.0f + Middle - Nudge);
    }

    private static void Draw(ResourceLocation texture, float x, float y)
    {
        Minecraft.GetInstance().Textures.BindTexture(texture);
        Tesselator tesselator = Tesselator.GetInstance();
        BufferBuilder builder = tesselator.Builder;
        builder.Begin();
        builder.VertexUV(x - HalfWidth, y + HalfWidth, Depth, 0.0f, 1.0f);
        builder.VertexUV(x + HalfWidth, y + HalfWidth, Depth, 1.0f, 1.0f);
        builder.VertexUV(x + HalfWidth, y - HalfWidth, Depth, 1.0f, 0.0f);
        builder.VertexUV(x - HalfWidth, y - HalfWidth, Depth, 0.0f, 0.0f);
        tesselator.End();
    }

    private static ResourceLocation[] CreateTextures()
    {
        string[] names =
        {
            "small_hollow_hill", "medium_hollow_hill", "large_hollow_hill", "hedge_maze", "quest_grove",
            "naga_courtyard", "lich_tower", "labyrinth", "hydra_lair", "knight_stronghold", "dark_tower", "yeti_lair",
            "aurora_palace", "troll_caves", "final_castle"
        };
        var textures = new ResourceLocation[names.Length];
        for (int i = 0; i < names.Length; ++i)
            textures[i] = new ResourceLocation(TwilightForestMod.Id + ":textures/map/decorations/" + names[i] + ".png");
        return textures;
    }
}
