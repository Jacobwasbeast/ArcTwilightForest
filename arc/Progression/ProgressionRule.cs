using Arc.Api.GameRules;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Progression;

internal static class ProgressionRule
{
    private static GameRuleKey<bool> s_key;

    internal static void Register() => s_key = GameRuleRegistry.Register("tfEnforcedProgression",
        GameRuleCategory.Player, GameRuleFactory.CreateBooleanRule(true));

    internal static bool IsEnforced(ServerLevel level) => ModGameRules.Of(level.Server).GetBoolean(s_key);

    internal static bool Binds(Player player)
    {
        if (player.Abilities.Instabuild || player.IsSpectator())
            return false;
        return player.Level is ServerLevel level ? IsEnforced(level) : LockView.Of(player).IsEnforced;
    }
}
