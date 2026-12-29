using System;
using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ArcTwilightForest.Fields;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Rendering;

internal sealed class ForceFieldModel : ContextualBlockModel
{
    private const string Prefix = "block/";
    private const string Suffix = "_force_field";
    private const int SideCount = 6;
    private static readonly string[] s_sides = { "down", "up", "north", "south", "west", "east" };
    [ThreadStatic] private static int[] t_linksBeside;

    private readonly List<FieldFace> _faces;

    private ForceFieldModel(JavaBakedModel original, List<FieldFace> faces) : base(original) => _faces = faces;

    internal static JavaBakedModel Link(ModelLoadingContext context, Identifier id, JavaBakedModel model)
    {
        string path = id.GetPath();
        if (id.GetNamespace() != TwilightForestMod.Id || !path.StartsWith(Prefix, StringComparison.Ordinal)
                                                      || !path.EndsWith(Suffix, StringComparison.Ordinal))
            return model;
        var faces = new List<FieldFace>(model.Quads.Count);
        foreach (JsonValue element in context.LoadModel(id).Members["elements"].Items)
        {
            JsonValue condition = element.Members["condition"];
            for (int i = 0; i < SideCount; ++i)
            {
                if (element.Members["faces"].Members.ContainsKey(s_sides[i]))
                    faces.Add(new FieldFace(condition, Direction.Values[i], model.Quads[faces.Count]));
            }
        }

        return new ForceFieldModel(model, faces);
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        int links = ForceFieldBlock.GetLinks(context.State, context.View, context.Pos);
        int[] linksBeside = t_linksBeside ??= new int[SideCount];
        foreach (Direction side in Direction.Values)
        {
            BlockPos beside = context.Pos.Relative(side);
            BlockState state = context.View.GetBlockState(beside);
            linksBeside[side.Data3D] = state.GetBlock() is ForceFieldBlock
                ? ForceFieldBlock.GetLinks(state, context.View, beside)
                : 0;
        }

        foreach (FieldFace face in _faces)
        {
            if (face.IsShown(links, linksBeside))
                quads.Add(face.Quad);
        }
    }
}
