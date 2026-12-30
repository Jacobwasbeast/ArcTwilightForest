using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class Lounge
{
    internal static void Build(PieceCanvas canvas, Random random, int y)
    {
        BuildBar(canvas, y);
        BuildLibrary(canvas, y);
        BuildSeats(canvas, y + 1);
        canvas.Set(TowerBlocks.Lamp, 8, y + 3, 8);
        canvas.Set(Fittings.MakeLever(random.NextBoolean() ? LeverDirection.DownX : LeverDirection.DownZ), 8, y + 2, 8);
        TowerFurniture.BuildPlanter(canvas, random, 6, y + 1, 12);
    }

    private static void BuildBar(PieceCanvas canvas, int y)
    {
        TowerFurniture.BuildDais(canvas, y);
        foreach (int x in new[] { 13, 15 })
            TowerFurniture.BuildNiche(canvas, MakeDispenser(Direction.North), x, y, 1, Direction.South);
        foreach (int z in new[] { 3, 5 })
            TowerFurniture.BuildNiche(canvas, MakeDispenser(Direction.East), 17, y, z, Direction.West);
        canvas.Set(GameBlocks.BrewingStand.DefaultBlockState, 13, y + 2, 5);
        canvas.Set(GameBlocks.Cauldron.DefaultBlockState.SetValue(CauldronBlock.Level, 3), 15, y + 2, 3);
    }

    private static void BuildLibrary(PieceCanvas canvas, int y)
    {
        BlockState shelf = GameBlocks.Bookshelf.DefaultBlockState;
        canvas.Fill(TowerBlocks.Towerwood, 10, y + 1, 17, 17, y + 4, 17);
        canvas.Fill(TowerBlocks.Towerwood, 17, y + 1, 10, 17, y + 4, 17);
        foreach (int start in new[] { 11, 14 })
        {
            canvas.Fill(shelf, start, y + 1, 17, start + 1, y + 4, 17);
            canvas.Fill(shelf, 17, y + 1, start, 17, y + 4, start + 1);
        }
    }

    private static void BuildSeats(PieceCanvas canvas, int y)
    {
        canvas.Set(TowerBlocks.MakeStair(Direction.South, true), 13, y, 14);
        canvas.Set(TowerBlocks.MakeStair(Direction.East, true), 14, y, 14);
        canvas.Set(TowerBlocks.MakeStair(Direction.North, true), 14, y, 13);
        canvas.Set(TowerBlocks.MakeStair(Direction.West, true), 13, y, 13);
        canvas.Set(TowerBlocks.MakeStair(Direction.East), 11, y, 13);
        canvas.Set(TowerBlocks.MakeStair(Direction.South), 13, y, 11);
    }

    private static BlockState MakeDispenser(Direction facing) =>
        GameBlocks.Dispenser.DefaultBlockState.SetValue(DispenserBlock.Facing, facing);
}
