using Arc.Api.ScreenHandler;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Uncrafting;

public sealed class UncraftingTableBlock : Block
{
    internal UncraftingTableBlock() : base(Material.Wood)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Powered, false));
    }

    private static BooleanProperty Powered { get; } = (BooleanProperty)BooleanProperty.Create("powered");

    public override bool TestUse() => true;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!level.IsClientSide && player is ServerPlayer opener)
            opener.OpenHandledScreen(new UncraftingOpening(pos));
        return true;
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        ReadSignal(level, pos, state);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos) =>
        ReadSignal(level, pos, state);

    public override BlockState GetBlockState(int data) => DefaultBlockState.SetValue(Powered, data != 0);

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Powered) ? 1 : 0;

    public override BlockStateDefinition CreateBlockStateDefinition() => new(this, new Property[] { Powered }, 1);

    private static void ReadSignal(Level level, BlockPos pos, BlockState state)
    {
        bool isPowered = level.HasNeighborSignal(pos);
        if (!level.IsClientSide && state.GetValue(Powered) != isPowered)
            level.SetBlockAndUpdate(pos, state.SetValue(Powered, isPowered));
    }
}
