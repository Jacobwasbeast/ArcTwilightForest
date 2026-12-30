using ArcTwilightForest.Building;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Util.Text;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trophies;

public abstract class TrophyBlock : BoxedBlock, IEntityBlock
{
    private const int RareChance = 50;

    private protected TrophyBlock(TrophyKind kind) : base(Material.Decoration, MaterialColor.None)
    {
        Kind = kind;
        BlockEntity = true;
        StoresAllStates = true;
    }

    internal static BooleanProperty Powered { get; } = (BooleanProperty)BooleanProperty.Create("powered");

    internal TrophyKind Kind { get; }

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightTrophies.Type.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Invisible;

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Kind.Item;

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state) => new(Kind.Item);

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        bool isPowered = level.HasNeighborSignal(pos);
        if (isPowered == state.GetValue(Powered))
            return;
        if (isPowered)
            Cry(level, pos);
        level.SetBlockAndUpdate(pos, state.SetValue(Powered, isPowered));
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData, StringId.TooltipsUse) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => true;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (level is not ServerLevel server)
            return true;
        Cry(level, pos);
        Kind.Spark(server, pos);
        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (level.GetBlock(pos) == this)
            return;
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    private void Cry(Level level, BlockPos pos)
    {
        TrophyCry cry = Kind.RareCry is { } rare && level.Random.NextInt(RareChance) == 0 ? rare : Kind.Cry;
        cry.Play(level, pos);
    }
}
