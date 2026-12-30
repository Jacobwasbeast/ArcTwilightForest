using ArcTwilightForest.Mobs.Monsters.Tower;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class WingRooms
{
    private const int Kinds = 8;

    internal static void Furnish(PieceCanvas canvas, Random random, int size, int y)
    {
        bool isLarge = size > WingTower.SmallSize;
        switch (random.NextInt(Kinds))
        {
            case 0 when !isLarge:
                BuildTrapFloor(canvas, y);
                break;
            case 0:
            case 1:
                BuildSpawner(canvas, random, isLarge, y);
                break;
            case 2:
                BuildLounge(canvas, isLarge, y);
                break;
            case 3:
                BuildShelf(canvas, isLarge ? 4 : 3, y, isLarge ? 3 : 2);
                BuildShelf(canvas, isLarge ? 9 : 7, y, isLarge ? 3 : 2);
                break;
            case 4:
                BuildPulser(canvas, isLarge ? 6 : 5, y + 1, isLarge ? 4 : 3);
                break;
            case 5:
                BuildLampLift(canvas, isLarge ? 5 : 3, y, isLarge ? 5 : 4);
                break;
            case 6:
                BuildPuzzleChest(canvas, isLarge ? 4 : 3, y, isLarge ? 5 : 4);
                break;
        }
    }

    private static void BuildTrapFloor(PieceCanvas canvas, int y)
    {
        canvas.Fill(TowerBlocks.Reappearing, 4, y, 3, 7, y, 5);
        canvas.Fill(TowerBlocks.Plate, 4, y + 1, 2, 7, y + 1, 2);
        canvas.Fill(TowerBlocks.Plate, 4, y + 1, 6, 7, y + 1, 6);
    }

    private static void BuildSpawner(PieceCanvas canvas, Random random, bool isLarge, int y)
    {
        int x = isLarge ? 4 : 3;
        int z = isLarge ? 5 : 4;
        bool hasGolem = isLarge && random.NextBoolean();
        TowerFurniture.BuildCage(canvas, x, y, z);
        canvas.SetSpawner((hasGolem ? TowerMonsters.Golem : TowerMonsters.Broodling).GameType, x + 1, y + 2, z + 1);
    }

    private static void BuildLounge(PieceCanvas canvas, bool isLarge, int y)
    {
        int x = isLarge ? 9 : 7;
        int z = isLarge ? 4 : 3;
        canvas.Set(TowerBlocks.MakeStair(Direction.South), x, y + 1, z);
        canvas.Set(TowerBlocks.MakeStair(Direction.West), x, y + 1, z + 1);
        canvas.Set(TowerBlocks.MakeStair(Direction.North), x, y + 1, z + 2);
        x = isLarge ? 5 : 3;
        canvas.Set(TowerBlocks.MakeStair(Direction.South, true), x, y + 1, z);
        canvas.Set(TowerBlocks.TopSlab, x, y + 1, z + 1);
        canvas.Set(TowerBlocks.MakeStair(Direction.North, true), x, y + 1, z + 2);
    }

    private static void BuildShelf(PieceCanvas canvas, int x, int y, int z)
    {
        canvas.Set(TowerBlocks.MakeStair(Direction.North), x, y + 1, z);
        canvas.Set(TowerBlocks.MakeStair(Direction.North, true), x, y + 2, z);
        canvas.Set(TowerBlocks.MakeStair(Direction.South), x, y + 1, z + 3);
        canvas.Set(TowerBlocks.MakeStair(Direction.South, true), x, y + 2, z + 3);
        canvas.Fill(GameBlocks.Bookshelf.DefaultBlockState, x, y + 1, z + 1, x, y + 2, z + 2);
    }

    private static void BuildPulser(PieceCanvas canvas, int x, int y, int z)
    {
        canvas.Set(Fittings.MakePiston(GameBlocks.StickyPiston, Direction.South), x, y, z + 1);
        canvas.Set(TowerBlocks.Encased, x, y, z);
        canvas.Set(TowerBlocks.Wire, x + 1, y, z);
        canvas.Set(TowerBlocks.Plate, x + 2, y, z);
        canvas.Set(GameBlocks.Repeater.DefaultBlockState.SetValue(HorizontalDirectionalBlock.FacingProperty,
            Direction.West).SetValue(RepeaterBlock.Delay, 2), x - 1, y, z);
        canvas.Fill(TowerBlocks.Wire, x - 2, y, z, x - 2, y, z + 1);
        canvas.Set(TowerBlocks.Wire, x - 1, y, z + 1);
    }

    private static void BuildLampLift(PieceCanvas canvas, int x, int y, int z)
    {
        canvas.Set(Fittings.MakePiston(GameBlocks.StickyPiston, Direction.UP), x, y + 1, z);
        canvas.Set(TowerBlocks.Lamp, x, y + 2, z);
        canvas.Set(TowerBlocks.Encased, x, y + 1, z + 1);
        canvas.Set(Fittings.MakeLever(LeverDirection.North), x, y + 1, z + 2);
        canvas.Set(TowerBlocks.Encased, x, y + 3, z - 1);
        canvas.Set(Fittings.MakeLever(LeverDirection.South, true), x, y + 3, z - 2);
    }

    private static void BuildPuzzleChest(PieceCanvas canvas, int x, int y, int z)
    {
        TowerFurniture.BuildCage(canvas, x, y, z);
        foreach (int level in new[] { y + 1, y + 3 })
        {
            canvas.Fill(TowerBlocks.Towerwood, x, level, z + 1, x + 2, level, z + 1);
            canvas.Fill(TowerBlocks.Towerwood, x + 1, level, z, x + 1, level, z + 2);
        }

        canvas.Set(TowerBlocks.Encased, x + 1, y + 1, z + 1);
        canvas.Set(TowerBlocks.Air, x + 1, y + 3, z);
        canvas.Set(Fittings.MakePiston(GameBlocks.StickyPiston, Direction.North), x + 1, y + 3, z - 1);
        canvas.Set(TowerBlocks.Encased, x + 1, y + 3, z - 2);
        canvas.Set(Fittings.MakeLever(LeverDirection.West), x + 2, y + 3, z - 2);
        canvas.SetChest(TowerTreasure.Loot, x + 1, y + 2, z + 1);
    }
}
