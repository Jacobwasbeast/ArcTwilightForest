using ArcTwilightForest.Mobs.Bosses;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal static class MushroomRooms
{
    internal static void BuildGarden(PieceCanvas canvas)
    {
        Plant(canvas);
        BlockState red = Overgrowth.GetCap(true);
        BlockState brown = Overgrowth.GetCap(false);
        GrowMushroom(canvas, 5, 2, 9, red);
        GrowMushroom(canvas, 5, 3, 9, red);
        GrowMushroom(canvas, 9, 2, 5, red);
        GrowMushroom(canvas, 6, 3, 4, brown);
        GrowMushroom(canvas, 10, 1, 9, brown);
        GrowInCorner(canvas, 1, 3, 1, red, 1, 1);
        GrowInCorner(canvas, 14, 4, 1, brown, -1, 1);
        GrowInCorner(canvas, 1, 2, 14, brown, 1, -1);
        GrowInCorner(canvas, 14, 1, 14, brown, -1, -1);
    }

    internal static void BuildLair(PieceCanvas canvas)
    {
        Plant(canvas);
        BlockState red = Overgrowth.GetCap(true);
        BlockState brown = Overgrowth.GetCap(false);
        canvas.Fill(red, 1, 1, 1, 3, 1, 3);
        canvas.Fill(red, 1, 2, 1, 1, 3, 4);
        canvas.Fill(red, 2, 2, 1, 4, 3, 1);
        canvas.Fill(red, 1, 4, 1, 3, 4, 3);
        canvas.SetChest(Rooms.Loot, 3, 2, 3);
        canvas.Fill(red, 12, 1, 12, 14, 1, 14);
        canvas.Fill(red, 14, 2, 11, 14, 3, 14);
        canvas.Fill(red, 11, 2, 14, 14, 3, 14);
        canvas.Fill(red, 12, 4, 12, 14, 4, 14);
        canvas.SetChest(Rooms.Loot, 12, 2, 12);
        canvas.Fill(red, 1, 1, 12, 3, 1, 14);
        canvas.Fill(red, 1, 2, 11, 1, 3, 14);
        canvas.Fill(red, 2, 2, 14, 4, 3, 14);
        canvas.Fill(red, 1, 4, 12, 3, 4, 14);
        canvas.SetChest(Rooms.Loot, 3, 2, 12);
        canvas.Fill(brown, 12, 1, 1, 14, 1, 3);
        canvas.Fill(brown, 11, 2, 1, 14, 3, 1);
        canvas.Fill(brown, 14, 2, 2, 14, 3, 4);
        canvas.Fill(brown, 12, 4, 1, 14, 4, 3);
        canvas.SetChest(Rooms.Loot, 12, 2, 3);
        canvas.Fill(brown, 5, 4, 5, 7, 5, 7);
        canvas.Fill(red, 8, 4, 8, 10, 5, 10);
        canvas.Set(TwilightBosses.Minoshroom.Spawner.DefaultBlockState, 7, 2, 7);
    }

    private static void Plant(PieceCanvas canvas)
    {
        for (int x = 1; x < Rooms.Inside; ++x)
        for (int z = 1; z < Rooms.Inside; ++z)
        {
            int crowding = Rooms.MeasureCrowding(x, z);
            Overgrowth.SpreadMycelium(canvas, x, z, crowding + 1);
            if (canvas.Random.NextInt(crowding) > 0)
                canvas.Set(Overgrowth.PickMushroom(canvas.Random), x, 1, z);
        }
    }

    private static void GrowMushroom(PieceCanvas canvas, int x, int y, int z, BlockState cap)
    {
        for (int stepX = -1; stepX <= 1; ++stepX)
        for (int stepZ = -1; stepZ <= 1; ++stepZ)
            canvas.Set(TurnCap(cap, stepX, stepZ), x + stepX, y, z + stepZ);
        canvas.Fill(Overgrowth.GetStem(), x, 1, z, x, y - 1, z);
    }

    private static void GrowInCorner(PieceCanvas canvas, int x, int y, int z, BlockState cap, int stepX, int stepZ)
    {
        if (y > 1)
            canvas.Set(GameBlocks.MushroomStem.DefaultBlockState, x, y - 1, z);
        canvas.Set(TurnCap(cap, 0, 0), x, y, z);
        canvas.Set(TurnCap(cap, stepX, stepZ), x + stepX, y, z);
        canvas.Set(TurnCap(cap, stepX, stepZ), x, y, z + stepZ);
    }

    private static BlockState TurnCap(BlockState cap, int stepX, int stepZ) => cap
        .SetValue(HugeMushroomBlock.UP, true).SetValue(HugeMushroomBlock.Down, false)
        .SetValue(HugeMushroomBlock.North, stepZ > 0).SetValue(HugeMushroomBlock.South, stepZ < 0)
        .SetValue(HugeMushroomBlock.West, stepX > 0).SetValue(HugeMushroomBlock.East, stepX < 0);
}
