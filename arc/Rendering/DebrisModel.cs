using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcTwilightForest.Reactor;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering;

internal sealed class DebrisModel : ContextualBlockModel
{
    internal const string Id = "block/reactor_debris";
    private const double Pixels = 16.0;
    private static readonly string[] s_names = { "netherrack", "bedrock", "nether_portal", "obsidian" };

    private readonly TextureAtlasSprite[] _sprites = new TextureAtlasSprite[DebrisShape.TextureCount];

    internal DebrisModel(JavaBakedModel original, IIconRegister atlas) : base(original)
    {
        for (int i = 0; i < _sprites.Length; ++i)
            _sprites[i] = atlas.RegisterIcon("minecraft:block/" + s_names[i]);
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        if (context.View.GetBlockEntity(context.Pos) is not DebrisBlockEntity debris)
            return;
        AABB box = debris.Shape.Box;
        var from = new Vec3(box.MinX * Pixels, box.MinY * Pixels, box.MinZ * Pixels);
        var to = new Vec3(box.MaxX * Pixels, box.MaxY * Pixels, box.MaxZ * Pixels);
        var mesh = new MeshBuilder();
        foreach (Direction side in Direction.Values)
            mesh.AddFace(side, _sprites[debris.Shape.GetTexture(side.Data3D)], from, to);
        quads.AddRange(mesh.Build());
    }
}
