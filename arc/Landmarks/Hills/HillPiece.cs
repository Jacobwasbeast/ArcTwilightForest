using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Hills;

internal abstract class HillPiece : LandmarkPiece
{
    protected HillPiece(BlockPos start, HillSize size, int lowest)
        : base(new BoundingBox(start.X + 1 - size.Radius, lowest, start.Z + 1 - size.Radius,
            start.X + 1 + size.Radius, lowest + size.Height, start.Z + 1 + size.Radius), Direction.South)
    {
        Size = size;
        Center = Box.GetCenter();
    }

    protected HillSize Size { get; }
    protected BlockPos Center { get; }

    protected double GetCeiling(double distance) =>
        Math.Cos(distance / Size.Width * Math.PI) * Size.Width / 4.0;

    protected double MeasureSquare(BlockPos pos)
    {
        double alongX = pos.X - Center.X - 0.5;
        double alongZ = pos.Z - Center.Z - 0.5;
        return alongX * alongX + alongZ * alongZ;
    }

    protected static void Drain(PieceCanvas canvas, int x, int z, int top, int depth, Block soil, BlockState filling)
    {
        bool hasFloor = false;
        int highest = Math.Min(top, canvas.Level.GetHeightmapHeight(x, z));
        for (int y = highest; y >= top - depth; --y)
        {
            var pos = new BlockPos(x, y, z);
            BlockState state = canvas.Level.GetBlockState(pos);
            if (state.GetMaterial() == Material.Water)
                canvas.Level.SetBlock(pos, GameBlocks.Air.DefaultBlockState, Block.UpdateClients, false);
            else if (state.GetMaterial() != Material.Air)
                hasFloor = true;
            if (hasFloor && (state.GetBlock() == GameBlocks.Dirt || state.GetBlock() == soil))
                canvas.Level.SetBlock(pos, filling, Block.UpdateClients, false);
        }
    }
}
