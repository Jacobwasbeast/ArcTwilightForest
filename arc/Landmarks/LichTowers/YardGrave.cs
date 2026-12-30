using System;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class YardGrave : TowerPart
{
    internal YardGrave(JoinedTemplate join) : base(join, new PartRole(0, BeardKind.Box, 1))
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        Direction front = Join.Source.Front;
        BoundingBox clip = canvas.Clip;
        int x0 = Math.Max(clip.X0, Box.X0 + 1 + Math.Min(front.StepX, 0));
        int x1 = Math.Min(clip.X1, Box.X1 - 1 + Math.Max(front.StepX, 0));
        int z0 = Math.Max(clip.Z0, Box.Z0 + 1 + Math.Min(front.StepZ, 0));
        int z1 = Math.Min(clip.Z1, Box.Z1 - 1 + Math.Max(front.StepZ, 0));
        BlockState dirt = GameBlocks.Dirt.DefaultBlockState;
        for (int x = x0; x <= x1; ++x)
        for (int z = z0; z <= z1; ++z)
        {
            int ground = canvas.Level.GetHeightmapHeight(x, z);
            for (int y = Box.Y0; y >= ground; --y)
                canvas.Put(dirt, new BlockPos(x, y, z));
        }

        base.Build(canvas);
    }
}
