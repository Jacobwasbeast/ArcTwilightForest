using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcTwilightForest.Giants;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering;

internal sealed class GiantModel : ContextualBlockModel
{
    internal const string Prefix = "block/giant_";
    private const int SideCount = 6;
    private const int Size = GiantBlock.Size;

    private readonly JavaModelQuad[] _tiles = new JavaModelQuad[SideCount * Size * Size];

    internal GiantModel(JavaBakedModel original) : base(original)
    {
        foreach (Direction side in Direction.Values)
        {
            for (int tile = 0; tile < Size * Size; ++tile)
                _tiles[side.Data3D * Size * Size + tile] = Cut(original.Quads[side.Data3D], side, tile);
        }
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        foreach (Direction side in Direction.Values)
            quads.Add(_tiles[side.Data3D * Size * Size + FindTile(context.WorldPos, side)]);
    }

    private static JavaModelQuad Cut(JavaModelQuad whole, Direction side, int tile)
    {
        JavaModelQuad quad = new MeshBuilder().AddFace(side, whole.Sprite);
        quad.CullFace = side.Data3D;
        quad.TintIndex = 0;
        foreach (float[] uv in quad.Uv)
            Shrink(uv, tile);
        Shrink(quad.UvCentre, tile);
        return quad;
    }

    private static void Shrink(float[] uv, int tile)
    {
        const float Pixels = 16.0f / Size;
        uv[0] = uv[0] / Size + tile % Size * Pixels;
        uv[1] = uv[1] / Size + tile / Size * Pixels;
    }

    private static int FindTile(BlockPos pos, Direction side)
    {
        const int Mask = Size - 1;
        int across = side.Data3D switch
        {
            (int)DirectionId.North => ~pos.X,
            (int)DirectionId.West => pos.Z,
            (int)DirectionId.East => ~pos.Z,
            _ => pos.X
        };
        int down = side.Data3D switch
        {
            (int)DirectionId.Up => pos.Z,
            _ => side.Axis == DirectionAxis.Y ? ~pos.Z : ~pos.Y
        };
        return (across & Mask) + (down & Mask) * Size;
    }
}
