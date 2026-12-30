using System;
using ArcTwilightForest.Landmarks.Hills;
using ArcTwilightForest.Mobs.Bosses;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Lairs;

internal sealed class YetiLairPiece : HillPiece
{
    private const int Shift = 7;
    private const int Rise = 1;
    private const int FloorHeight = 5;
    private const int CeilingHeight = 15;
    private const int CeilingSlope = 6;
    private const int HallRadius = 24;
    private const int IceRadius = 34;
    private const int IceDepth = 6;

    internal YetiLairPiece(BlockPos start, HillSize size) : base(start.Offset(Shift, 0, Shift), size, start.Y + Rise)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        int floor = Box.Y0 + FloorHeight;
        FreezeFloor(canvas, floor);
        foreach (BlockPos spot in Size.Spikes.EachSpot(canvas.Clip))
        {
            int alongX = Math.Abs(spot.X - Center.X);
            int alongZ = Math.Abs(spot.Z - Center.Z);
            if (alongX > HallRadius || alongZ > HallRadius)
                continue;
            int ceiling = floor + CeilingHeight - Math.Min(alongX, alongZ) / CeilingSlope;
            SpikeBuilder.Grow(canvas.Level, new BlockPos(spot.X, ceiling, spot.Z),
                Size.Spikes.PickHanging(canvas.Random), canvas.Random, true, SpikeBuilder.AnyHeight);
        }

        canvas.Set(TwilightBosses.AlphaYeti.Spawner.DefaultBlockState, Size.Radius, 2, Size.Radius);
    }

    private void FreezeFloor(PieceCanvas canvas, int floor)
    {
        BoundingBox clip = canvas.Clip;
        for (int x = Math.Max(clip.X0, Center.X - IceRadius + 1); x < Math.Min(clip.X1 + 1, Center.X + IceRadius); ++x)
        for (int z = Math.Max(clip.Z0, Center.Z - IceRadius + 1); z < Math.Min(clip.Z1 + 1, Center.Z + IceRadius); ++z)
            Drain(canvas, x, z, floor, IceDepth, GameBlocks.SnowBlock, GameBlocks.PackedIce.DefaultBlockState);
    }
}
