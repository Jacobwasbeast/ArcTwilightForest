using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Trees.Shapes;

internal static class LeafDungeon
{
    private const int LeafRadius = 5;
    private const int WallRadius = 3;
    private const int RoomRadius = 2;

    private static readonly ResourceLocation s_monster = new("minecraft:spider");
    private static readonly ResourceLocation s_loot = new(TwilightForestMod.Id + ":tree_cache");

    internal static void Place(TreePlacer tree, BlockPos center)
    {
        BranchBlob.PlaceLeaves(tree, center, LeafRadius);
        BranchBlob.Fill(tree, center, WallRadius, false, tree.ReplaceWithWood);
        BranchBlob.Fill(tree, center, RoomRadius, true, pos => tree.Place(pos, GameBlocks.Air.DefaultBlockState));
        PlaceChest(tree, center.Below());
        tree.Place(center, GameBlocks.Spawner.DefaultBlockState);
        if (tree.Level.GetBlockEntity(center) is MobSpawnerBlockEntity spawner)
            spawner.Spawner.SetEntityId(s_monster);
    }

    private static void PlaceChest(TreePlacer tree, BlockPos floor)
    {
        Direction side = DirectionPlane.Horizontal.GetRandomDirection(tree.Random);
        BlockPos pos = floor.Relative(side, RoomRadius);
        tree.Place(pos, GameBlocks.Chest.DefaultBlockState.SetValue(ChestBlock.Facing,
            side.GetOpposite()));
        if (tree.Level.GetBlockEntity(pos) is ChestBlockEntity chest)
            chest.SetLootTable(s_loot, tree.Random.NextLong());
    }
}
