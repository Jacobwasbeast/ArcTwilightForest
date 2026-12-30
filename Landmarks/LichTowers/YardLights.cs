using System;
using ArcTwilightForest.Candles;
using ArcTwilightForest.Ironwork;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class YardLights : LandmarkPiece
{
    private const float Chance = 0.125f;
    private const int EdgeWidth = 3;

    internal YardLights(BoundingBox box, Direction facing) : base(box, facing)
    {
    }

    internal override int SpawnList => PartRole.NoSpawns;

    internal override void Build(PieceCanvas canvas)
    {
        BoundingBox clip = canvas.Clip;
        for (int z = Math.Max(Box.Z0, clip.Z0 + 1); z <= Math.Min(Box.Z1, clip.Z1 - 1); ++z)
        for (int x = Math.Max(Box.X0, clip.X0 + 1); x <= Math.Min(Box.X1, clip.X1 - 1); ++x)
        {
            int edge = Facing.Axis == DirectionAxis.Z
                ? Math.Min(x - Box.X0, Box.X1 - x)
                : Math.Min(z - Box.Z0, Box.Z1 - z);
            var pos = new BlockPos(x, canvas.Level.GetHeightmapHeight(x, z), z);
            if (edge >= EdgeWidth || canvas.Random.NextFloat() > Chance || !IsOpen(canvas.Level, pos))
                continue;
            canvas.Put(TwilightIronwork.Fence.DefaultBlockState, pos);
            canvas.Put(TwilightRegistry.FindBlock(RoomLights.PlainCandle).DefaultBlockState
                .SetValue(CandleBlock.Lit, true), pos.Above());
        }
    }

    private static bool IsOpen(Level level, BlockPos pos) =>
        level.IsEmptyBlock(pos) && level.IsEmptyBlock(pos.Relative(Direction.North)) &&
        level.IsEmptyBlock(pos.Relative(Direction.South)) && level.IsEmptyBlock(pos.Relative(Direction.East)) &&
        level.IsEmptyBlock(pos.Relative(Direction.West));
}
