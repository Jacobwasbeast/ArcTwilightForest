using ArcTwilightForest.Sounds;
using ArcTwilightForest.Tower;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Jets;

public sealed class EncasedSmokerBlock : SmokerBlock
{
    private const float Volume = 0.3f;
    private const float Pitch = 0.6f;

    internal EncasedSmokerBlock() : base(Material.Wood, MaterialColor.Sand)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(VanishingBlock.Active, false));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        bool isPowered = level.HasNeighborSignal(pos);
        if (level.IsClientSide || state.GetValue(VanishingBlock.Active) == isPowered)
            return;
        level.SetBlockAndUpdate(pos, state.SetValue(VanishingBlock.Active, isPowered));
        level.PlaySound(null, pos, TwilightSounds.SmokerStart, SoundSource.Blocks, Volume, Pitch,
            TwilightSounds.Range);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { VanishingBlock.Active }, 1);
    }

    internal override bool IsSmoking(BlockState state) => state.GetValue(VanishingBlock.Active);
}
