using System;
using ArcTwilightForest.Building;
using ArcTwilightForest.Landmarks.Hills;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.TrollCaves;

internal abstract class TrollCavern : TowerPiece
{
    internal const int TunnelHeight = 15;

    private const int RockRatio = 5;
    private const int VeinRarity = 4;
    private const int LowestGrass = TerrainHeights.SeaLevel + 16;
    private const int GrassLayers = 15;

    protected TrollCavern(int depth, BoundingBox box, Direction facing, int size, int height) : base(depth, box, facing)
    {
        Size = size;
        Height = height;
    }

    internal override BeardKind Beard => BeardKind.Bury;
    protected int Size { get; }
    protected int Height { get; }

    protected void Hollow(PieceCanvas canvas)
    {
        int threshold = Size / RockRatio;
        int solid = threshold * threshold;
        BoundingBox part = canvas.Reach;
        for (int x = Math.Max(0, part.X0); x <= Math.Min(Size - 1, part.X1); ++x)
        for (int z = Math.Max(0, part.Z0); z <= Math.Min(Size - 1, part.Z1); ++z)
        {
            int edge = Math.Min(x, Size - 1 - x) * Math.Min(z, Size - 1 - z);
            for (int y = 0; y < Height; ++y)
            {
                int openness = edge * Math.Min(y * 2, Height - 1 - y);
                if (openness < solid)
                    continue;
                Block block = canvas.Get(x, y, z).GetBlock();
                if (CaveMushrooms.IsCap(block))
                    continue;
                if (openness > solid)
                    canvas.Set(GameBlocks.Air.DefaultBlockState, x, y, z);
                else if (block == GameBlocks.Stone && canvas.Random.NextInt(VeinRarity) == 0)
                    canvas.Set(TwilightMasonry.Trollsteinn.DefaultBlockState, x, y, z);
            }
        }
    }

    protected void GrowSpikes(PieceCanvas canvas)
    {
        SpikeSet spikes = SpikeKinds.TrollCaves;
        Random random = canvas.Random;
        int ceiling = Box.Y0 + Height;
        foreach (BlockPos spot in spikes.EachSpot(FindOverlap(canvas.Clip)))
        {
            if (canvas.Level.GetBlockState(new BlockPos(spot.X, ceiling + 1, spot.Z)).GetMaterial() != Material.Air)
                SpikeBuilder.Grow(canvas.Level, new BlockPos(spot.X, ceiling, spot.Z), spikes.PickHanging(random),
                    random, true, SpikeBuilder.AnyHeight);
            if (random.NextFloat() < spikes.FloorChance)
                SpikeBuilder.Grow(canvas.Level, new BlockPos(spot.X, Box.Y0, spot.Z), SpikeKinds.Stone, random, false,
                    SpikeBuilder.AnyHeight);
        }
    }

    protected BlockPos PickSpot(Random random) =>
        new(random.NextInt(Size - 1), 0, random.NextInt(Size - 1));

    protected static void Scatter(PieceCanvas canvas, Feature feature, Random random, BlockPos spot)
    {
        var own = new Random(random.NextLong());
        if (canvas.Contains(spot.X, spot.Y, spot.Z))
            feature.Place(canvas.Level, own, canvas.Find(spot.X, spot.Y, spot.Z));
    }

    protected static void ScatterAbove(PieceCanvas canvas, Feature feature, Random random, BlockPos spot)
    {
        var own = new Random(random.NextLong());
        if (!canvas.Contains(spot.X, spot.Y, spot.Z))
            return;
        BlockPos found = canvas.Find(spot.X, spot.Y, spot.Z);
        for (int y = LowestGrass; y < LowestGrass + GrassLayers; ++y)
        {
            var pos = new BlockPos(found.X, y, found.Z);
            if (canvas.Level.GetBlockState(pos.Above()).GetMaterial() != Material.Air)
                continue;
            feature.Place(canvas.Level, own, pos);
            return;
        }
    }

    protected BlockPos PickOpening(Random random, Rotation turn)
    {
        int margin = Size / 4;
        int along = margin + random.NextInt(Size - margin * 2);
        if (turn == Rotation.None)
            return new BlockPos(Size - 1, 0, along);
        if (turn == Rotation.Clockwise180)
            return new BlockPos(0, 0, along);
        int y = random.NextInt(margin) - random.NextInt(margin);
        return new BlockPos(along, y, turn == Rotation.Clockwise90 ? Size - 1 : 0);
    }

    protected BlockPos FindCaveCorner(BlockPos opening, int size, Direction facing) =>
        FindCornerBehind(opening, size, facing).Relative(facing.GetClockWise(), 2);

    protected bool TryAddTunnel(LandmarkLayout layout, Rotation turn, BlockPos opening, int size)
    {
        Direction facing = turn.Rotate(Facing);
        var tunnel = new TrollTunnel(Depth + 1, FindCaveCorner(opening, size, facing), facing, size);
        LandmarkPiece obstacle = layout.FindCollision(tunnel.Box);
        if (obstacle != null && obstacle != this)
            return false;
        layout.Add(tunnel);
        tunnel.Grow(layout);
        return true;
    }

    private BoundingBox FindOverlap(BoundingBox clip) => new(Math.Max(Box.X0, clip.X0), Box.Y0,
        Math.Max(Box.Z0, clip.Z0), Math.Min(Box.X1, clip.X1), Box.Y1, Math.Min(Box.Z1, clip.Z1));
}
