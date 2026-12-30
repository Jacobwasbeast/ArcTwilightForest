using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using GameItems = ConsolesForever.Items.Items;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class Forge
{
    private const int FuelSlot = 1;
    private const int LowestFuel = 4;
    private const int FuelRange = 5;

    internal static void Build(PieceCanvas canvas, Random random, int y)
    {
        TowerFurniture.BuildDais(canvas, y);
        canvas.Fill(TowerBlocks.Encased, 12, y + 1, 17, 17, y + 4, 17);
        canvas.Fill(TowerBlocks.Encased, 17, y + 1, 12, 17, y + 4, 17);
        canvas.Fill(TowerBlocks.Towerwood, 13, y + 1, 13, 16, y + 1, 16);
        canvas.Fill(TowerBlocks.MakeStair(Direction.West), 12, y + 1, 12, 12, y + 1, 16);
        canvas.Fill(TowerBlocks.MakeStair(Direction.North), 12, y + 1, 12, 16, y + 1, 12);
        foreach (int x in new[] { 13, 15 })
        {
            BuildFurnace(canvas, random, x, y, 1, Direction.South);
            BuildFurnace(canvas, random, x, y, 17, Direction.North);
        }

        foreach (int z in new[] { 3, 5, 13, 15 })
            BuildFurnace(canvas, random, 17, y, z, Direction.West);
        TowerFurniture.BuildPost(canvas, 17, y, 9);
        TowerFurniture.BuildPost(canvas, 9, y, 17);
        canvas.Set(PickAnvil(random), 13, y + 2, 5);
        canvas.Set(PickAnvil(random), 13, y + 2, 13);
        TowerFurniture.BuildFirePit(canvas, 6, y + 1, 12);
    }

    private static void BuildFurnace(PieceCanvas canvas, Random random, int x, int y, int z, Direction side)
    {
        BlockState furnace = GameBlocks.Furnace.DefaultBlockState.SetValue(FurnaceBlock.Facing, side.GetOpposite());
        TowerFurniture.BuildNiche(canvas, furnace, x, y, z, side);
        if (!random.NextBoolean())
            return;
        int fuel = LowestFuel + random.NextInt(FuelRange);
        BlockPos pos = canvas.Find(x, y + 3, z);
        if (canvas.Clip.IsInside(pos) && canvas.Level.GetBlockEntity(pos) is FurnaceBlockEntity stove)
            stove.SetItem(FuelSlot, new ItemInstance(GameItems.Charcoal, fuel));
    }

    private static BlockState PickAnvil(Random random) =>
        AnvilBlock.ByDamage[random.NextInt(AnvilBlock.ByDamage.Length)].DefaultBlockState
            .SetValue(AnvilBlock.Facing, Direction.From2DDataValue(random.NextInt(4)));
}
