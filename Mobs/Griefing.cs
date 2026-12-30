using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.GameRules;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs;

internal static class Griefing
{
    private const float Unbreakable = 50.0f;

    internal static bool IsAllowed(Level level) => level.GetGameRules().GetBoolean((int)GameRulesRule.Mobgriefing);

    internal static bool CanBreak(Level level, BlockPos pos, BlockState state)
    {
        if (state.GetMaterial() == Material.Air || level.GetBlockEntity(pos) != null)
            return false;
        float hardness = state.GetDestroySpeed(level, pos);
        return hardness is >= 0.0f and < Unbreakable;
    }
}
