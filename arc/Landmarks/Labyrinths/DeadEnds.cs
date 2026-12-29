using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal static class DeadEnds
{
    private const string Loot = "labyrinth_dead_end";
    private const int Width = 5;
    private const int Deepest = 3;

    internal static void BuildGate(PieceCanvas canvas)
    {
        canvas.Fill(LabyrinthBlocks.Fence, 1, 1, 0, 4, 4, 0);
        canvas.Clear(2, 1, 0, 3, 3, 0);
    }

    internal static void BuildChest(PieceCanvas canvas) => BuildAltar(canvas, GameBlocks.Chest);

    internal static void BuildTrappedChest(PieceCanvas canvas)
    {
        BuildAltar(canvas, GameBlocks.TrappedChest);
        canvas.Fill(LabyrinthBlocks.Tnt, 2, 0, 3, 3, 0, 4);
    }

    internal static void BuildTripwireChest(PieceCanvas canvas)
    {
        BuildAltar(canvas, GameBlocks.Chest);
        BlockState hook = GameBlocks.TripwireHook.DefaultBlockState.SetValue(TripWireHookBlock.Attached, true);
        BlockState wire = GameBlocks.Tripwire.DefaultBlockState.SetValue(TripWireBlock.Attached, true);
        canvas.Set(hook.SetValue(TripWireHookBlock.Facing, Direction.West), 1, 1, 2);
        canvas.Set(hook.SetValue(TripWireHookBlock.Facing, Direction.East), 4, 1, 2);
        canvas.Fill(wire, 2, 1, 2, 3, 1, 2);
        BlockState tnt = LabyrinthBlocks.Tnt.SetValue(TntBlock.Explode, true);
        canvas.Set(tnt, 0, 0, 2);
        canvas.Clear(0, -1, 2, 1, -1, 2);
        canvas.Fill(tnt, 2, 0, 3, 3, 0, 4);
    }

    internal static void BuildTorches(PieceCanvas canvas)
    {
        BuildGate(canvas);
        canvas.Fill(LabyrinthBlocks.MakeTorch(Direction.South), 2, 1, 4, 3, 4, 4);
        canvas.Fill(LabyrinthBlocks.MakeTorch(Direction.West), 1, 1, 1, 1, 4, 4);
        canvas.Fill(LabyrinthBlocks.MakeTorch(Direction.East), 4, 1, 1, 4, 4, 4);
    }

    internal static void BuildFountain(PieceCanvas canvas) =>
        BuildFountain(canvas, GameBlocks.Water.DefaultBlockState);

    internal static void BuildLavaFountain(PieceCanvas canvas) =>
        BuildFountain(canvas, GameBlocks.Lava.DefaultBlockState);

    internal static void BuildLamps(PieceCanvas canvas)
    {
        BuildGate(canvas);
        canvas.Set(LabyrinthBlocks.MakeTorch(Direction.West), 1, 3, 3);
        canvas.Set(LabyrinthBlocks.MakeTorch(Direction.East), 4, 3, 3);
    }

    internal static void BuildRoots(PieceCanvas canvas)
    {
        for (int x = 1; x < Width; ++x)
        for (int z = 0; z < Width; ++z)
            Overgrowth.HangRoots(canvas, x, z, z);
    }

    internal static void BuildMushrooms(PieceCanvas canvas)
    {
        for (int x = 1; x < Width; ++x)
        for (int z = 0; z < Width; ++z)
        {
            Overgrowth.SpreadMycelium(canvas, x, z, z + 2);
            if (canvas.Random.NextInt(z + 2) > 0)
                canvas.Set(Overgrowth.PickMushroom(canvas.Random), x, 1, z);
        }

        bool isRed = canvas.Random.NextBoolean();
        Overgrowth.GrowAgainstWall(canvas, Overgrowth.GetCap(isRed), 1, 2, Deepest);
        Overgrowth.GrowAgainstWall(canvas, Overgrowth.GetCap(!isRed), 4, 3, Deepest);
        int height = canvas.Random.NextInt(4) + 1;
        int side = canvas.Random.NextInt(3) + 2;
        canvas.Fill(Overgrowth.GetStem(), side, 1, 4, side, height, 4);
        canvas.Fill(Overgrowth.GetCap(canvas.Random.NextBoolean()), side - 1, height, 3, side + 1, height, 4);
    }

    private static void BuildFountain(PieceCanvas canvas, BlockState liquid)
    {
        BuildGate(canvas);
        canvas.Fill(LabyrinthBlocks.Brick, 1, 1, 4, 4, 4, 4);
        canvas.Clear(2, 0, 3, 3, 0, 3);
        canvas.Fill(liquid, 2, 3, 4, 3, 3, 4);
    }

    private static void BuildAltar(PieceCanvas canvas, ChestBlock chest)
    {
        canvas.Fill(GameBlocks.OakPlanks.DefaultBlockState, 2, 1, 4, 3, 1, 4);
        canvas.Fill(LabyrinthBlocks.MakeStair(Direction.North), 2, 1, 3, 3, 1, 3);
        canvas.SetDoubleChest(chest, Loot, Loot, Direction.South, 2, (2, 4), (3, 4));
        canvas.Fill(LabyrinthBlocks.Cut, 1, 1, 0, 4, 3, 1);
        canvas.Fill(LabyrinthBlocks.Decorative, 1, 4, 0, 4, 4, 1);
        canvas.Fill(LabyrinthBlocks.Bars, 2, 1, 0, 3, 3, 1);
    }
}
