using ArcTwilightForest.Feats;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Building;

public sealed class AuroraBlock : Block
{
    private const float ConquerorProgress = 0.1f;

    internal AuroraBlock() : base(Material.Stone, MaterialColor.Ice)
    {
    }

    public override float GetDestroyProgress(BlockState state, Player player, Level level, BlockPos pos)
    {
        return ProgressFeats.Glacier.IsDoneBy(player)
            ? ConquerorProgress
            : base.GetDestroyProgress(state, player, level, pos);
    }
}
