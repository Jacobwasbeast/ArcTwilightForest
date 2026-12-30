using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Trees;

public class TwilightSaplingBlock : Bush, IBonemealableBlock
{
    private const int LightNeeded = 9;
    private const int GrowthOdds = 7;
    private const float BonemealChance = 0.45f;

    private static readonly AABB s_shape = AABB.NewPermanent(0.1, 0.0, 0.1, 0.9, 0.8, 0.9);

    private readonly SaplingGrowth _growth;

    internal TwilightSaplingBlock(SaplingGrowth growth)
    {
        _growth = growth;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Stage, 0));
    }

    internal static IntegerProperty Stage { get; } = (IntegerProperty)IntegerProperty.Create("stage", 0, 1);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide)
            return;
        base.Tick(level, pos, state, random);
        if (level.GetBlockState(pos).GetBlock() == this && level.GetRawBrightness(pos.Above()) >= LightNeeded &&
            random.NextInt(GrowthOdds) == 0)
            Advance(level, pos, state, random);
    }

    public bool IsValidBonemealTarget(Level level, BlockPos pos, BlockState state, bool isClientSide) => true;

    public bool IsBonemealSuccess(Level level, Random random, BlockPos pos, BlockState state)
    {
        return random.NextFloat() < BonemealChance;
    }

    public void PerformBonemeal(Level level, Random random, BlockPos pos, BlockState state)
    {
        Advance(level, pos, state, random);
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState.SetValue(Stage, data & 1);

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Stage);

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Stage }, 1);
    }

    private void Advance(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (state.GetValue(Stage) == 0)
            level.SetBlock(pos, state.Cycle(Stage), UpdateInvisible, false);
        else
            _growth.Grow(level, pos, state, random);
    }
}
