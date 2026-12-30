using ArcTwilightForest.Giants;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.TrollCaves;

internal sealed class TrollVault : TowerPiece
{
    private const int GiantMask = 3;
    private const int Reach = 8;
    private const int Span = 12;
    private const int Last = Span - 1;

    internal TrollVault(int depth, BlockPos middle) : base(depth, Measure(middle), Direction.South)
    {
    }

    internal override int SpawnList => -1;

    internal override void Build(PieceCanvas canvas)
    {
        canvas.Fill(TwilightGiants.Obsidian.DefaultBlockState, 0, 0, 0, Last, Last, Last);
        canvas.Clear(4, 4, 4, 7, 7, 7);
        canvas.Fill(GameBlocks.Cobblestone.DefaultBlockState, 5, 5, 5, 6, 5, 6);
        canvas.SetDoubleChest(GameBlocks.Chest, "troll_vault", "troll_vault_with_lamp", Direction.West, 6,
            (5, 5), (5, 6));
        canvas.SetDoubleChest(GameBlocks.Chest, CaveWalls.Loot, CaveWalls.Loot, Direction.West, 6, (6, 5), (6, 6));
    }

    private static BoundingBox Measure(BlockPos middle)
    {
        int x = (middle.X & ~GiantMask) - Reach;
        int y = middle.Y + GiantMask & ~GiantMask;
        int z = (middle.Z & ~GiantMask) - Reach;
        return new BoundingBox(x, y, z, x + Span, y + Span, z + Span);
    }
}
