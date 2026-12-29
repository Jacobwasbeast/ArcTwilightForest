using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Plants;

public sealed class TrollberBlock : TrollRootBlock
{
    private const float SoundRange = 16.0f;

    private readonly Block _picked;

    internal TrollberBlock(Block picked) => _picked = picked;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => true;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (level.IsClientSide)
            return true;
        level.SetBlockAndUpdate(pos, _picked.DefaultBlockState);
        level.PlaySound(null, pos, SoundEvents.SweetBerryBushPickBerries, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
        PopResource(level, pos, new ItemInstance(TwilightPlants.Torchberries));
        return true;
    }
}
