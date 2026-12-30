using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcTwilightForest.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering;

internal sealed class PatchModel : ContextualBlockModel
{
    private const int JoinCount = 16;

    private readonly List<JavaModelQuad>[] _meshes = new List<JavaModelQuad>[PatchShape.VariantCount * JoinCount];
    private readonly bool _isRagged;

    internal PatchModel(JavaBakedModel original, bool isRagged) : base(original) => _isRagged = isRagged;

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        BlockPos pos = context.WorldPos;
        BlockState state = context.State;
        int variant = PatchShape.VariantAt(pos.X, pos.Y, pos.Z);
        int joins = state.GetBlock().ConvertBlockStateToLegacyData(state);
        int index = variant * JoinCount + joins;
        _meshes[index] ??= new PatchMesh(Sprite ?? Particle).Build(variant, state, _isRagged);
        quads.AddRange(_meshes[index]);
    }
}
