using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Plants;

public sealed class FallenLeavesBlock : Bush
{
    internal const int MostLayers = 8;

    private const int FreeLayers = 2;
    private const double SlowdownPerLayer = 0.05;
    private const double LayerHeight = 0.125;
    private const double LowestHeight = 0.0125;

    private static readonly AABB[] s_shapes = MakeShapes();

    internal FallenLeavesBlock() : base(Material.ReplaceablePlant)
    {
        SetTicking(false);
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Layers, 1));
    }

    internal static IntegerProperty Layers { get; } = (IntegerProperty)IntegerProperty.Create("layers", 1, MostLayers);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shapes[state.GetValue(Layers) - 1];
    }

    public override bool MayReplaceWithPlace(LevelSource levelSource, BlockPos pos)
    {
        return levelSource.GetBlockState(pos).GetValue(Layers) == 1;
    }

    public override bool MayPlaceOn(Level level, BlockPos pos, BlockState state)
    {
        return state.GetMaterial() == Material.Water || ForestPlantBlock.HasSolidTop(level, pos);
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        int layers = state.GetValue(Layers);
        if (entity is LivingEntity)
            LeafLitter.Stir(level, pos, layers, entity);
        int deep = layers - FreeLayers;
        if (deep <= 0)
            return;
        double speed = 1.0 - SlowdownPerLayer * deep;
        entity.MakeStuckInBlock(state, speed, 1.0, speed);
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random) =>
        LeafLitter.Drop(level, pos, random);

    public override BlockState GetBlockState(int data)
    {
        return StateDefinition.Any().SetValue(Layers, (data & MostLayers - 1) + 1);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Layers) - 1;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Layers }, 1);
    }

    private static AABB[] MakeShapes()
    {
        var shapes = new AABB[MostLayers];
        for (int i = 0; i < shapes.Length; ++i)
            shapes[i] = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, i == 0 ? LowestHeight : i * LayerHeight, 1.0);
        return shapes;
    }
}
