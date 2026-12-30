using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcTwilightForest.Geometry;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Aurora;

internal sealed class NoiseModel : ContextualBlockModel
{
    internal const string Id = "block/aurora_block";
    private const int VariantCount = 16;

    private readonly List<JavaModelQuad>[] _variants = new List<JavaModelQuad>[VariantCount];

    internal NoiseModel(JavaBakedModel original, IIconRegister atlas) : base(original)
    {
        for (int i = 0; i < VariantCount; ++i)
        {
            var mesh = new MeshBuilder();
            var sprite = atlas.RegisterIcon(TwilightForestMod.Id + ":" + Id + "_" + i);
            foreach (Direction side in Direction.Values)
                mesh.AddFace(side, sprite).TintIndex = 0;
            _variants[i] = mesh.Build();
        }
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        quads.AddRange(_variants[SimplexNoise.PickVariant(context.WorldPos, VariantCount)]);
    }
}
