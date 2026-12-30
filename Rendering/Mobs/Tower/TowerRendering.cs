using ArcTwilightForest.Mobs.Monsters.Tower;

namespace ArcTwilightForest.Rendering.Mobs.Tower;

internal static class TowerRendering
{
    private const float BroodlingShadow = 0.6f;
    private const float BroodlingSize = 0.7f;
    private const float GhastlingShadow = 0.625f;
    private const float GhastguardShadow = 3.0f;

    internal static void Register()
    {
        MobRendering.Add(TowerMonsters.Broodling, dispatcher =>
            new ForestSpiderRenderer(dispatcher, BroodlingShadow, "towerbroodling", BroodlingSize));
        MobRendering.Add(TowerMonsters.Golem, dispatcher => new CarminiteGolemRenderer(dispatcher));
        MobRendering.Add(TowerMonsters.Ghastling,
            dispatcher => new CarminiteGhastRenderer(dispatcher, GhastlingShadow, false));
        MobRendering.Add(TowerMonsters.Ghastguard,
            dispatcher => new CarminiteGhastRenderer(dispatcher, GhastguardShadow, true));
        MobRendering.Add(TowerMonsters.Borer, dispatcher => new TowerwoodBorerRenderer(dispatcher));
    }
}
