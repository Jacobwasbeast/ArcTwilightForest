using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Levels.Generation.Features.Trees;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class RoomDecor : TowerPart
{
    private const string Sapling = "sapling";
    private const string Tree = "tree";

    private static readonly Block[] s_plants =
    {
        GameBlocks.OakSapling, GameBlocks.SpruceSapling, GameBlocks.BirchSapling, GameBlocks.JungleSapling,
        GameBlocks.RedMushroom, GameBlocks.BrownMushroom
    };

    private static readonly Feature[] s_trees =
    {
        new TreeFeature(false), new SpruceFeature(false), new BirchFeature(false, false),
        new TreeFeature(false, 4, GameBlocks.JungleLog.DefaultBlockState, GameBlocks.JungleLeaves.DefaultBlockState,
            false)
    };

    internal RoomDecor(JoinedTemplate join) : base(join, PartRole.Fitting, TowerMasonry.Room)
    {
    }

    protected override void Furnish(PieceCanvas canvas, string marker, BlockPos pos)
    {
        canvas.Put(GameBlocks.Air.DefaultBlockState, pos);
        Random random = canvas.Random;
        if (marker == Sapling || marker == Tree &&
            !s_trees[random.NextInt(s_trees.Length)].Place(canvas.Level, random, pos))
            canvas.Put(s_plants[random.NextInt(s_plants.Length)].DefaultBlockState, pos);
    }
}
