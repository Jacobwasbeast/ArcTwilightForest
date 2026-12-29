using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcTwilightForest.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering;

internal sealed class PatchMesh
{
    private const float ModelSize = 16.0f;
    private const long TuftFactor = 42317861L;
    private const long WestFactor = 7L;
    private const long EastFactor = 17L;
    private const long NorthFactor = 23L;
    private const long SouthFactor = 11L;

    private readonly MeshBuilder _mesh = new();
    private readonly TextureAtlasSprite _sprite;

    internal PatchMesh(TextureAtlasSprite sprite) => _sprite = sprite;

    internal List<JavaModelQuad> Build(int variant, BlockState state, bool isRagged)
    {
        var random = new Random(variant);
        PatchShape free = PatchShape.FromSeed(random.NextLong());
        bool north = state.GetValue(PatchBlock.North);
        bool east = state.GetValue(PatchBlock.East);
        bool south = state.GetValue(PatchBlock.South);
        bool west = state.GetValue(PatchBlock.West);
        AddBox(free.Join(north, east, south, west));
        if (isRagged)
        {
            long westSeed = Mix(random.NextLong(), WestFactor);
            long eastSeed = Mix(random.NextLong(), EastFactor);
            long northSeed = Mix(random.NextLong(), NorthFactor);
            long southSeed = Mix(random.NextLong(), SouthFactor);
            if (!west)
                AddTuftsAlongZ(free, westSeed, free.MinX - 1);
            if (!east)
                AddTuftsAlongZ(free, eastSeed, free.MaxX);
            if (!north)
                AddTuftsAlongX(free, northSeed, free.MinZ - 1);
            if (!south)
                AddTuftsAlongX(free, southSeed, free.MaxZ);
        }

        return _mesh.Build();
    }

    private void AddTuftsAlongZ(PatchShape free, long seed, int x)
    {
        int start = free.MinZ + PickSize(seed, 12);
        int first = PickSize(seed, 15);
        int gap = PickSize(seed, 18);
        int second = PickSize(seed, 21);
        int end = free.MaxZ - gap;
        if (end - first - second <= start)
        {
            AddBox(new PatchShape(x, start, x + 1, end));
            return;
        }

        AddBox(new PatchShape(x, start, x + 1, start + first));
        AddBox(new PatchShape(x, end - second, x + 1, end));
    }

    private void AddTuftsAlongX(PatchShape free, long seed, int z)
    {
        int start = free.MinX + PickSize(seed, 12);
        int end = free.MaxX - PickSize(seed, 18);
        AddBox(new PatchShape(start, z, start + PickSize(seed, 15), z + 1));
        AddBox(new PatchShape(end - PickSize(seed, 21), z, end, z + 1));
    }

    private void AddBox(PatchShape shape)
    {
        var from = new Vec3(shape.MinX, 0.0, shape.MinZ);
        var to = new Vec3(shape.MaxX, 1.0, shape.MaxZ);
        foreach (Direction side in Direction.Values)
        {
            if (side != Direction.Down)
                MapFromAbove(_mesh.AddFace(side, _sprite, from, to), side);
        }
    }

    private static void MapFromAbove(JavaModelQuad quad, Direction side)
    {
        quad.UvCentre[0] = 0.0f;
        quad.UvCentre[1] = 0.0f;
        for (int i = 0; i < quad.Position.Length; ++i)
        {
            float[] position = quad.Position[i];
            float inward = side != Direction.UP && position[1] == 0.0f ? 1.0f : 0.0f;
            quad.Uv[i][0] = position[0] * ModelSize - side.StepX * inward;
            quad.Uv[i][1] = position[2] * ModelSize - side.StepZ * inward;
            quad.UvCentre[0] += quad.Uv[i][0] / quad.Position.Length;
            quad.UvCentre[1] += quad.Uv[i][1] / quad.Position.Length;
        }
    }

    private static long Mix(long seed, long factor) => seed * seed * TuftFactor + seed * factor;

    private static int PickSize(long seed, int shift) => (int)(seed >> shift & 3L) + 1;
}
