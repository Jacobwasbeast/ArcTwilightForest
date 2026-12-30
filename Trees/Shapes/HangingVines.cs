using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Trees.Shapes;

internal static class HangingVines
{
    private const int Length = 5;

    internal static void Place(TreePlacer tree, float chance)
    {
        foreach (BlockPos leaf in tree.Leaves)
        {
            foreach (Direction direction in DirectionPlane.Horizontal.Iterator())
            {
                if (tree.Random.NextFloat() < chance)
                    Hang(tree, leaf.Relative(direction), direction.GetOpposite());
            }
        }
    }

    internal static BlockState FacingTo(Direction support)
    {
        BooleanProperty face = support == Direction.North ? VineBlock.North
            : support == Direction.South ? VineBlock.South
            : support == Direction.East ? VineBlock.East : VineBlock.West;
        return GameBlocks.Vine.DefaultBlockState.SetValue(face, true);
    }

    private static void Hang(TreePlacer tree, BlockPos top, Direction support)
    {
        BlockState vine = FacingTo(support);
        for (int i = 0; i < Length && tree.Level.IsEmptyBlock(top.Below(i)); ++i)
            tree.Place(top.Below(i), vine);
    }
}
