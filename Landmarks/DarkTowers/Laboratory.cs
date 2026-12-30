using ArcTwilightForest.Woods;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Items;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class Laboratory
{
    internal const int ReactorClearance = 13;

    private static BlockState Redstone => GameBlocks.RedstoneBlock.DefaultBlockState;

    internal static void Build(PieceCanvas canvas, int y, bool hasReactor)
    {
        BuildPictures(canvas, y);
        if (hasReactor)
            BuildReactor(canvas, y + 1);
        BuildPress(canvas, y + 1);
        BuildPushers(canvas, y + 1);
    }

    private static void BuildPictures(PieceCanvas canvas, int y)
    {
        TowerFurniture.BuildDais(canvas, y);
        BlockState log = TwilightWoods.Dark.Log.DefaultBlockState;
        foreach (int x in new[] { 13, 15 })
            canvas.Fill(log, x, y + 2, 1, x, y + 4, 1);
        foreach (int z in new[] { 3, 5 })
            canvas.Fill(log, 17, y + 2, z, 17, y + 4, z);
        canvas.Set(GameBlocks.CraftingTable.DefaultBlockState, 14, y + 2, 4);
        Item towerwood = Item.ByBlock(TowerBlocks.Towerwood.GetBlock());
        Item encased = Item.ByBlock(TowerBlocks.Encased.GetBlock());
        for (int step = -1; step <= 1; ++step)
        for (int row = -1; row <= 1; ++row)
        {
            bool isCorner = step != 0 && row != 0;
            bool isMiddle = step == 0 && row == 0;
            Hang(canvas, isCorner ? TwilightRegistry.FindItem("borer_essence") :
                isMiddle ? GameItems.GhastTear : GameItems.Redstone, 14 + step, y + 3 + row, 1, Direction.South);
            Hang(canvas, isCorner ? encased : isMiddle ? TwilightRegistry.FindItem("carminite") : towerwood, 17,
                y + 3 + row, 4 + step, Direction.West);
        }
    }

    private static void Hang(PieceCanvas canvas, Item item, int x, int y, int z, Direction side)
    {
        Direction facing = canvas.Turn(side).GetOpposite();
        BlockPos pos = canvas.Find(x, y, z).Relative(facing);
        if (!canvas.Clip.IsInside(pos))
            return;
        var frame = new ItemFrame(canvas.Level, pos, facing);
        frame.SetItem(new ItemInstance(item), false);
        canvas.Level.AddEntity(frame);
    }

    private static void BuildReactor(PieceCanvas canvas, int y)
    {
        BlockState obsidian = GameBlocks.Obsidian.DefaultBlockState;
        BlockState netherrack = GameBlocks.Netherrack.DefaultBlockState;
        foreach (int level in new[] { y, y + 2 })
        {
            canvas.Fill(netherrack, 13, level, 13, 15, level, 15);
            canvas.Set(Redstone, 14, level, 14);
        }

        foreach (int x in new[] { 13, 15 })
        foreach (int z in new[] { 13, 15 })
        {
            canvas.Fill(obsidian, x, y, z, x, y + 2, z);
            canvas.Set(netherrack, x, y + 1, z);
        }

        canvas.Set(TowerBlocks.Reactor, 14, y + 1, 14);
    }

    private static void BuildPress(PieceCanvas canvas, int y)
    {
        BuildSwitch(canvas, 14, y, 17, LeverDirection.East);
        canvas.Set(Fittings.MakePiston(GameBlocks.Piston, Direction.South), 14, y + 1, 17);
        canvas.Set(Redstone, 14, y + 1, 16);
        BuildSwitch(canvas, 17, y, 14, LeverDirection.South);
        canvas.Set(Fittings.MakePiston(GameBlocks.Piston, Direction.East), 17, y + 1, 14);
        canvas.Set(Redstone, 16, y + 1, 14);
    }

    private static void BuildPushers(PieceCanvas canvas, int y)
    {
        canvas.Set(Redstone, 14, y + 1, 11);
        BuildSwitch(canvas, 14, y, 11, LeverDirection.East, true);
        canvas.Set(Fittings.MakePiston(GameBlocks.Piston, Direction.North), 14, y + 1, 10);
        BuildSwitch(canvas, 14, y, 9, LeverDirection.East);
        canvas.Set(Fittings.MakePiston(GameBlocks.StickyPiston, Direction.North), 14, y + 1, 9);
        canvas.Set(Redstone, 11, y + 1, 14);
        BuildSwitch(canvas, 11, y, 14, LeverDirection.South, true);
        canvas.Set(Fittings.MakePiston(GameBlocks.Piston, Direction.West), 10, y + 1, 14);
        BuildSwitch(canvas, 9, y, 14, LeverDirection.South);
        canvas.Set(Fittings.MakePiston(GameBlocks.StickyPiston, Direction.West), 9, y + 1, 14);
    }

    private static void BuildSwitch(PieceCanvas canvas, int x, int y, int z, LeverDirection side,
        bool isPowered = false)
    {
        canvas.Set(TowerBlocks.Encased, x, y, z);
        bool isAlongX = side == LeverDirection.East;
        canvas.Set(Fittings.MakeLever(side, isPowered), isAlongX ? x - 1 : x, y, isAlongX ? z : z - 1);
    }
}
