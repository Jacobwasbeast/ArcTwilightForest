using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Plants;

public sealed class TorchberryPlantBlock : HangingPlantBlock, IBonemealableBlock
{
    private const int BareLight = 1;
    private const int RipeLight = 7;
    private const float SoundRange = 16.0f;

    internal TorchberryPlantBlock() : base(AABB.NewPermanent(0.0625, 0.125, 0.0625, 0.9375, 1.0, 0.9375))
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(HasTorchberries, false));
    }

    internal static BooleanProperty HasTorchberries { get; } =
        (BooleanProperty)BooleanProperty.Create("has_torchberries");

    public override int GetLightEmission(BlockState state)
    {
        return state.GetValue(HasTorchberries) ? RipeLight : BareLight;
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData, StringId.TooltipsCollect) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return state.GetValue(HasTorchberries);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!state.GetValue(HasTorchberries))
            return false;
        if (level.IsClientSide)
            return true;
        level.SetBlockAndUpdate(pos, state.SetValue(HasTorchberries, false));
        level.PlaySound(null, pos, SoundEvents.SweetBerryBushPickBerries, SoundSource.Blocks, 1.0f, 1.0f,
            SoundRange);
        PopResource(level, pos, new ItemInstance(TwilightPlants.Torchberries));
        return true;
    }

    public bool IsValidBonemealTarget(Level level, BlockPos pos, BlockState state, bool isClientSide)
    {
        return !state.GetValue(HasTorchberries);
    }

    public bool IsBonemealSuccess(Level level, Random random, BlockPos pos, BlockState state) => true;

    public void PerformBonemeal(Level level, Random random, BlockPos pos, BlockState state)
    {
        level.SetBlockAndUpdate(pos, state.SetValue(HasTorchberries, true));
    }

    public override BlockState GetBlockState(int data) => StateDefinition.Any().SetValue(HasTorchberries, data != 0);

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(HasTorchberries) ? 1 : 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { HasTorchberries }, 1);
    }
}
