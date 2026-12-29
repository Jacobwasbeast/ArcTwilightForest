using System;
using ArcTwilightForest.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Hills;

internal sealed class HollowHillPiece : HillPiece
{
    private const float SpawnerChance = 0.025f;
    private const float PrizeChance = 0.05f;
    private const double Filled = 0.85;
    private const double DrainPerLevel = 16.5;
    private const double FloorShare = 20.0;
    private const double FloorBias = 0.25;
    private const double PrizeOffset = 1.4142135623730951;
    private const int SpikeLeeway = 4;

    internal HollowHillPiece(BlockPos start, HillSize size) : base(start, size, start.Y - size.Depth)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        DrainWater(canvas);
        foreach (BlockPos spot in Size.Spikes.EachSpot(canvas.Clip))
        {
            double square = MeasureSquare(spot);
            if (square > Size.Radius * Size.Radius * Filled)
                continue;
            double distance = Math.Sqrt(square);
            int ceiling = Box.Y0 + (int)Math.Ceiling(GetCeiling(distance));
            int floor = Box.Y0 + (int)Math.Floor(GetFloor(distance) + FloorBias);
            Random random = canvas.Random;
            SpikeBuilder.Grow(canvas.Level, new BlockPos(spot.X, ceiling, spot.Z), Size.Spikes.PickHanging(random),
                random, true, SpikeBuilder.AnyHeight);
            float roll = random.NextFloat();
            if (roll < PrizeChance)
                PlacePrize(canvas, new BlockPos(spot.X, floor, spot.Z), roll < SpawnerChance);
            else if (random.NextFloat() < Size.Spikes.FloorChance)
                SpikeBuilder.Grow(canvas.Level, new BlockPos(spot.X, floor, spot.Z), SpikeKinds.Stone, random, false,
                    ceiling - floor + SpikeLeeway);
        }
    }

    private void DrainWater(PieceCanvas canvas)
    {
        double reach = Size.Level * DrainPerLevel;
        BoundingBox clip = canvas.Clip;
        for (int x = Math.Max(clip.X0, Box.X0); x <= Math.Min(clip.X1, Box.X1); ++x)
        {
            for (int z = Math.Max(clip.Z0, Box.Z0); z <= Math.Min(clip.Z1, Box.Z1); ++z)
            {
                int alongX = Center.X - x;
                int alongZ = Center.Z - z;
                if (alongX * alongX + alongZ * alongZ < reach * reach)
                    Drain(canvas, x, z, TerrainHeights.SeaLevel, Size.Level * 3 + 2, GameBlocks.Sand,
                        GameBlocks.Stone.DefaultBlockState);
            }
        }
    }

    private void PlacePrize(PieceCanvas canvas, BlockPos spot, bool isSpawner)
    {
        double angle = canvas.Random.NextFloat() * Math.Tau;
        BlockPos pos = spot.Offset((int)Math.Round(Math.Cos(angle) * PrizeOffset), 0,
            (int)Math.Round(Math.Sin(angle) * PrizeOffset));
        if (!canvas.Clip.IsInside(pos))
            return;
        if (isSpawner)
            canvas.SetSpawner(Size.SpawnerMobs[canvas.Random.NextInt(Size.SpawnerMobs.Length)], pos.Above());
        else
            canvas.PlaceChest(Size.Loot, Facing, pos.Above());
        canvas.Level.SetBlock(pos.Below(), GameBlocks.Cobblestone.DefaultBlockState, Block.UpdateClients, false);
        canvas.Level.SetBlock(pos, GameBlocks.Cobblestone.DefaultBlockState, Block.UpdateClients, false);
    }

    private double GetFloor(double distance) =>
        Size.Level * 2 - Math.Cos(distance / Size.Width * Math.PI) * Size.Width / FloorShare + 1.0;
}
