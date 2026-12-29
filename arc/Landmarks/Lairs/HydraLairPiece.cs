using System;
using ArcTwilightForest.Landmarks.Hills;
using ArcTwilightForest.Mobs.Bosses;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Lairs;

internal sealed class HydraLairPiece : HillPiece
{
    private const int MouthWidth = 23;
    private const double ShellRadius = 36.5;
    private const double MouthRadius = 18.5;
    private const double Flatness = 80.0;
    private const double Filled = 0.9;
    private const float FloorShare = 0.667f;

    internal HydraLairPiece(BlockPos start, HillSize size) : base(start, size, start.Y)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        BlockState stone = GameBlocks.Stone.DefaultBlockState;
        Cover(canvas, Center.X, Box.Y0 - 4, Center.Z, ShellRadius,
            block => block == GameBlocks.GrassBlock || block == GameBlocks.Dirt, stone);
        Cover(canvas, Center.X - HydraMound.MouthOffset, Box.Y0 - 1, Center.Z - HydraMound.MouthOffset, MouthRadius,
            block => block == GameBlocks.Stone, GameBlocks.GrassBlock.DefaultBlockState);
        GrowSpikes(canvas);
        canvas.Set(TwilightBosses.Hydra.Spawner.DefaultBlockState, 27, 3, 27);
    }

    private static void Cover(PieceCanvas canvas, int centerX, int foot, int centerZ, double radius,
        Predicate<Block> isCovered, BlockState cover)
    {
        int reach = (int)radius;
        BoundingBox clip = canvas.Clip;
        for (int x = Math.Max(clip.X0, centerX - reach); x <= Math.Min(clip.X1, centerX + reach); ++x)
        for (int z = Math.Max(clip.Z0, centerZ - reach); z <= Math.Min(clip.Z1, centerZ + reach); ++z)
        {
            int alongX = x - centerX;
            int alongZ = z - centerZ;
            double height = (radius * radius - alongX * alongX - alongZ * alongZ) / Flatness;
            for (int y = 0; y < height; ++y)
            {
                var pos = new BlockPos(x, foot + y, z);
                if (isCovered(canvas.Level.GetBlockState(pos).GetBlock()))
                    canvas.Level.SetBlock(pos, cover, Block.UpdateClients, false);
            }
        }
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
