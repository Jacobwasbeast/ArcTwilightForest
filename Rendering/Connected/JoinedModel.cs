using System.Collections.Generic;
using Arc.Api.Client.Models;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Connected;

internal sealed class JoinedModel : ContextualBlockModel
{
    private const int SideCount = 6;
    private const int CornerCount = 4;
    private const double Middle = 8.0;
    private const int Uncovered = -1;
    private const double CarpetTop = 1.0;
    private const float Lift = 0.002f;

    private static readonly Direction[] s_aroundX = { Direction.UP, Direction.North, Direction.Down, Direction.South };
    private static readonly Direction[] s_aroundY =
    {
        Direction.North, Direction.East, Direction.South, Direction.West
    };
    private static readonly Direction[] s_aroundZ = { Direction.UP, Direction.East, Direction.Down, Direction.West };

    private readonly JoinedStyle _style;
    private readonly JavaModelQuad[] _parts = new JavaModelQuad[SideCount * CornerCount * Joint.Count];

    internal JoinedModel(JavaBakedModel original, JoinedStyle style, TextureAtlasSprite joined) : base(original)
    {
        _style = style;
        TextureAtlasSprite plain = original.Quads[original.Quads.Count - 1].Sprite;
        foreach (Direction side in Direction.Values)
        {
            for (int corner = 0; corner < CornerCount; ++corner)
            {
                for (int joint = 0; joint < Joint.Count; ++joint)
                    _parts[IndexOf(side, corner, joint)] =
                        Cut(side, corner, Joint.At(joint), Joint.At(joint).IsJoined ? joined : plain);
            }
        }
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        if (_style.HasBase)
            quads.AddRange(Quads.GetRange(0, SideCount));
        foreach (Direction side in Direction.Values)
        {
            Direction[] around = Around(side);
            bool isEdge = _style.IsCarpet && side.Axis != DirectionAxis.Y;
            for (int corner = 0; corner < CornerCount; ++corner)
            {
                if (isEdge)
                {
                    quads.Add(_parts[IndexOf(side, corner, 0)]);
                    continue;
                }

                Direction first = around[corner];
                Direction second = around[(corner + 1) % CornerCount];
                bool joinsFirst = Joins(context.View, context.Pos.Relative(first));
                bool joinsSecond = Joins(context.View, context.Pos.Relative(second));
                bool isFilled = joinsFirst && joinsSecond
                                           && Joins(context.View, context.Pos.Relative(first).Relative(second));
                int joint = corner % 2 == 0
                    ? Joint.Pick(joinsFirst, joinsSecond, isFilled)
                    : Joint.Pick(joinsSecond, joinsFirst, isFilled);
                quads.Add(_parts[IndexOf(side, corner, joint)]);
            }
        }
    }

    private bool Joins(LevelSource view, BlockPos pos) => _style.Joins(view.GetBlock(pos));

    private JavaModelQuad Cut(Direction side, int corner, Joint joint, TextureAtlasSprite sprite)
    {
        Direction[] around = Around(side);
        Direction first = around[corner];
        Direction second = around[(corner + 1) % CornerCount];
        var from = new Vec3(Low(side.StepX + first.StepX + second.StepX), Low(side.StepY + first.StepY + second.StepY),
            Low(side.StepZ + first.StepZ + second.StepZ));
        var to = new Vec3(from.X + Middle, from.Y + Middle, from.Z + Middle);
        if (_style.IsCarpet)
        {
            from.Y *= CarpetTop / Joint.Whole;
            to.Y *= CarpetTop / Joint.Whole;
        }

        JavaModelQuad quad = new MeshBuilder().AddFace(side, sprite, from, to);
        quad.CullFace = _style.IsCarpet && side == Direction.UP ? Uncovered : side.Data3D;
        quad.TintIndex = _style.Tint;
        quad.Emission = _style.Emission;
        if (_style.HasBase)
            Raise(quad, side);
        foreach (float[] uv in quad.Uv)
            Map(uv, joint);
        Map(quad.UvCentre, joint);
        return quad;
    }

    private static void Raise(JavaModelQuad quad, Direction side)
    {
        foreach (float[] corner in quad.Position)
        {
            corner[0] += side.StepX * Lift;
            corner[1] += side.StepY * Lift;
            corner[2] += side.StepZ * Lift;
        }
    }

    private static double Low(int step) => step > 0 ? Middle : 0.0;

    private static void Map(float[] uv, Joint joint)
    {
        uv[0] = joint.MapU(uv[0]);
        uv[1] = joint.MapV(uv[1]);
    }

    private static int IndexOf(Direction side, int corner, int joint)
    {
        return (side.Data3D * CornerCount + corner) * Joint.Count + joint;
    }

    private static Direction[] Around(Direction side)
    {
        if (side.Axis == DirectionAxis.X)
            return s_aroundX;
        return side.Axis == DirectionAxis.Y ? s_aroundY : s_aroundZ;
    }
}
