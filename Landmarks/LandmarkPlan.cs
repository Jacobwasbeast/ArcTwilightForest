using System;
using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Shaping;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks;

internal sealed class LandmarkPlan
{
    private const int BlocksPerChunk = 16;
    private const long SeedStepX = 341873128712L;
    private const long SeedStepZ = 132897987541L;
    private const long SeedStepPiece = 42317861L;

    private readonly LandmarkPiece[] _pieces;
    private readonly BlockPos _center;

    internal LandmarkPlan(LandmarkStyle style, LandmarkLayout layout)
    {
        Style = style;
        Start = layout.Start;
        _pieces = new LandmarkPiece[layout.Pieces.Count];
        var order = new long[_pieces.Length];
        for (int i = 0; i < _pieces.Length; ++i)
            order[i] = ((long)layout.Pieces[i].Order << 32) + i;
        Array.Sort(order);
        for (int i = 0; i < _pieces.Length; ++i)
            _pieces[i] = layout.Pieces[(int)order[i]];
        Bounds = new BoundingBox(_pieces[0].Box);
        foreach (LandmarkPiece piece in _pieces)
            Bounds.Expand(piece.Box);
        _center = Bounds.GetCenter();
        MobArea = new BoundingBox(Bounds.X0 - style.Margin, Bounds.Y0 - style.Margin, Bounds.Z0 - style.Margin,
            Bounds.X1 + style.Margin, Math.Min(Bounds.Y1 + style.Margin, style.HighestMob), Bounds.Z1 + style.Margin);
        var shapes = new List<TerrainShape>();
        foreach (LandmarkPiece piece in _pieces)
        {
            if (piece.Beard != BeardKind.None)
                shapes.Add(new BeardShape(piece.Box, piece.Beard, piece.GroundDelta));
        }

        style.AddShapes(this, shapes);
        Shapes = shapes;
    }

    internal LandmarkStyle Style { get; }
    internal BlockPos Start { get; }
    internal BoundingBox Bounds { get; }
    internal BoundingBox MobArea { get; }
    internal IReadOnlyList<LandmarkPiece> Pieces => _pieces;
    internal IReadOnlyList<TerrainShape> Shapes { get; }

    internal void Build(Level level, BoundingBox clip)
    {
        if (!Bounds.Intersects(clip))
            return;
        long seed = level.GetSeed() ^ clip.X0 * SeedStepX + clip.Z0 * SeedStepZ;
        for (int i = 0; i < _pieces.Length; ++i)
        {
            LandmarkPiece piece = _pieces[i];
            if (piece.Box.Intersects(clip))
                piece.Build(new PieceCanvas(level, clip, piece, new Random(seed + i * SeedStepPiece)));
        }
    }

    internal bool Refuses(LandUse use, BlockPos pos, int extra)
    {
        LandmarkClearance clearance = Style.Clearance;
        if ((clearance.Refused & use) == 0)
            return false;
        if (clearance.Chunks > 0.0f)
        {
            float reach = clearance.Chunks * BlocksPerChunk + extra;
            return Math.Abs(pos.X - _center.X) < reach && Math.Abs(pos.Z - _center.Z) < reach;
        }

        foreach (LandmarkPiece piece in _pieces)
        {
            if (!piece.IsOpenToGrowth && MeasureGap(piece.Box, pos) <= extra + piece.GrowthGap)
                return true;
        }

        return false;
    }

    internal bool Contains(BlockPos pos) =>
        Bounds.IsInside(pos) && Array.Exists(_pieces, piece => piece.Box.IsInside(pos));

    internal bool Guards(BlockPos pos) =>
        Bounds.IsInside(pos) && Array.Exists(_pieces, piece => piece.IsGuarded && piece.Box.IsInside(pos));

    internal int FindSpawnList(BlockPos pos)
    {
        int list = -1;
        foreach (LandmarkPiece piece in _pieces)
        {
            if (piece.SpawnList > list && piece.Box.IsInside(pos))
                list = piece.SpawnList;
        }

        return list;
    }

    private static int MeasureGap(BoundingBox box, BlockPos pos)
    {
        int alongX = Math.Max(box.X0 - pos.X, pos.X - box.X1);
        int alongY = Math.Max(box.Y0 - pos.Y, pos.Y - box.Y1);
        int alongZ = Math.Max(box.Z0 - pos.Z, pos.Z - box.Z1);
        return Math.Max(Math.Max(alongX, alongY), Math.Max(alongZ, 0));
    }
}
