using System;
using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;

namespace ArcTwilightForest.Rendering.Drawing;

internal sealed class DrawnModel
{
    private const int NoList = -1;
    private const int Corners = 4;
    private static int s_loads;

    private readonly Identifier _id;
    private readonly Func<JavaBakedModel> _find;
    private int _list = NoList;
    private int _loaded;

    internal DrawnModel(string path)
    {
        _id = new Identifier(TwilightForestMod.Id, path);
        _find = () => ModelLoadingRegistry.GetModel(_id) as JavaBakedModel;
    }

    internal DrawnModel(BlockState state) => _find = () => FindModel(state);

    internal static void Reload() => ++s_loads;

    internal void Request(ModelLoadingContext context) => context.AddModel(_id);

    internal void Draw()
    {
        if (_loaded != s_loads)
        {
            _loaded = s_loads;
            if (_list != NoList)
                GlStateManager.DeleteLists(_list, 1);
            _list = NoList;
        }

        if (_list == NoList && _find() is { } model)
            _list = Record(model.Quads);
        if (_list != NoList)
            GlStateManager.CallList(_list);
    }

    private static JavaBakedModel FindModel(BlockState state)
    {
        var parts = new List<JavaBakedModel>();
        JavaBlockModels.Get(state, 0, 0, 0, parts);
        return parts.Count > 0 ? parts[0] : null;
    }

    private static int Record(List<JavaModelQuad> quads)
    {
        int list = GlStateManager.GenLists(1);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        GlStateManager.NewList(list, 0);
        builder.Begin();
        foreach (JavaModelQuad quad in quads)
            AddQuad(builder, quad);
        builder.End();
        GlStateManager.EndList(list);
        return list;
    }

    private static void AddQuad(BufferBuilder builder, JavaModelQuad quad)
    {
        if (!SetNormal(builder, quad.Position))
            return;
        TextureAtlasSprite sprite = quad.Sprite;
        for (int i = 0; i < Corners; ++i)
        {
            float u = 0.0f;
            float v = 0.0f;
            JavaBlockModels.SpriteUv(quad, sprite, i, ref u, ref v);
            float[] corner = quad.Position[i];
            builder.VertexUV(corner[0], corner[1], corner[2], u, v);
        }
    }

    private static bool SetNormal(BufferBuilder builder, float[][] corners)
    {
        float ax = corners[2][0] - corners[0][0];
        float ay = corners[2][1] - corners[0][1];
        float az = corners[2][2] - corners[0][2];
        float bx = corners[3][0] - corners[1][0];
        float by = corners[3][1] - corners[1][1];
        float bz = corners[3][2] - corners[1][2];
        float x = ay * bz - az * by;
        float y = az * bx - ax * bz;
        float z = ax * by - ay * bx;
        float length = MathF.Sqrt(x * x + y * y + z * z);
        if (length == 0.0f)
            return false;
        builder.SetNormal(x / length, y / length, z / length);
        return true;
    }
}
