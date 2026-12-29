using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcTwilightForest.Building;
using ArcTwilightForest.Threads;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Threads;

internal sealed class RedThreadModel : ContextualBlockModel
{
    internal const string Id = "block/red_thread";
    private const string Art = "twilightforest:entity/red_thread";

    private readonly TextureAtlasSprite _sprite;

    internal RedThreadModel(JavaBakedModel original, IIconRegister atlas) : base(original) =>
        _sprite = atlas.RegisterIcon(Art);

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        var mesh = new MeshBuilder();
        foreach (Direction face in Direction.Values)
        {
            if (!SideFlags.Has(context.State, face))
                continue;
            Add(mesh, face, ThreadPiece.Centre);
            foreach (Direction arm in Direction.Values)
                if (arm.Axis != face.Axis &&
                    RedThreadBlock.Connects(context.View, context.Pos, context.State, face, arm))
                    Add(mesh, face, ThreadPiece.Find(face, arm));
        }

        quads.AddRange(mesh.Build());
    }

    private void Add(MeshBuilder mesh, Direction face, ThreadPiece piece)
    {
        ModelVertex a = piece.GetCorner(face, 0);
        ModelVertex b = piece.GetCorner(face, 1);
        ModelVertex c = piece.GetCorner(face, 2);
        ModelVertex d = piece.GetCorner(face, 3);
        mesh.AddQuad(_sprite, a, b, c, d);
        mesh.AddQuad(_sprite, d, c, b, a);
    }
}
