using System;
using ArcTwilightForest.Landmarks.Hills;
using ArcTwilightForest.Mobs.Bosses;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Lairs;

internal sealed class HydraLairPiece : HillPiece
{
    private const int MouthWidth = 23;
    private const float ShellRadius = 36.5f;
    private const float MouthRadius = 18.5f;
    private const float Steepness = 1.0f / 80.0f;
    private const double Filled = 0.9;
    private const float FloorShare = 0.667f;

    internal HydraLairPiece(BlockPos start, HillSize size) : base(start, size, start.Y)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        BlockState stone = GameBlocks.Stone.DefaultBlockState;
        var shell = new BlockPos(Center.X, Box.Y0 - 4, Center.Z);
        SoilDome.Cover(canvas, shell, ShellRadius, Steepness,
            block => block == GameBlocks.GrassBlock || block == GameBlocks.Dirt, stone);
        var mouth = new BlockPos(Center.X - HydraMound.MouthOffset, Box.Y0 - 1, Center.Z - HydraMound.MouthOffset);
        SoilDome.Cover(canvas, mouth, MouthRadius, Steepness, block => block == GameBlocks.Stone,
            GameBlocks.GrassBlock.DefaultBlockState);
        GrowSpikes(canvas);
        canvas.Set(TwilightBosses.Hydra.Spawner.DefaultBlockState, 27, 3, 27);
    }

    private void GrowSpikes(PieceCanvas canvas)
    {
        double reach = Filled * Size.Radius * Size.Radius;
        foreach (BlockPos spot in Size.Spikes.EachSpot(canvas.Clip))
        {
            int mouthX = spot.X - Center.X + HydraMound.MouthOffset;
            int mouthZ = spot.Z - Center.Z + HydraMound.MouthOffset;
            double square = MeasureSquare(spot);
            if (mouthX * mouthX + mouthZ * mouthZ < MouthWidth * MouthWidth ||
                square > canvas.Random.NextFloat() * Filled * reach)
                continue;
            int ceiling = Box.Y0 + (int)Math.Floor(GetCeiling(Math.Sqrt(square)));
            SpikeBuilder.Grow(canvas.Level, new BlockPos(spot.X, ceiling, spot.Z),
                Size.Spikes.PickHanging(canvas.Random), canvas.Random, true, SpikeBuilder.AnyHeight);
            if (canvas.Random.NextFloat() < Size.Spikes.FloorChance &&
                (canvas.Random.NextFloat() * FloorShare + 1.0f - FloorShare) * square / reach >= 1.0f - FloorShare)
                SpikeBuilder.Grow(canvas.Level, new BlockPos(spot.X, Box.Y0 + 1, spot.Z), SpikeKinds.Stone,
                    canvas.Random, false, SpikeBuilder.AnyHeight);
        }
    }
}
