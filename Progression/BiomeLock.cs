using ArcTwilightForest.Feats;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Progression;

internal sealed class BiomeLock
{
    private static readonly BiomeLock[] s_locks = new BiomeLock[(int)ForestBiome.Thornlands + 1];

    private BiomeLock(Feat key, BiomePenalty penalty, Landmark hint, string icon)
    {
        Key = key;
        Penalty = penalty;
        Hint = hint;
        Icon = icon;
    }

    internal Feat Key { get; }
    internal BiomePenalty Penalty { get; }
    internal Landmark Hint { get; }
    internal string Icon { get; }

    internal static void Register()
    {
        const string tower = "lich_tower_miniature_structure";
        const string lamp = "lamp_of_cinders";
        var dark = new BiomePenalty(PenaltyKind.Darkness, 0.0f);
        Add(ForestBiome.DarkForest, ProgressFeats.Lich, dark, Landmark.KnightStronghold, tower);
        Add(ForestBiome.DarkForestCenter, ProgressFeats.Knights, dark, Landmark.DarkTower, "knight_phantom_trophy");
        Add(ForestBiome.FinalPlateau, ProgressFeats.Troll, new BiomePenalty(PenaltyKind.AcidRain, 1.5f),
            Landmark.FinalCastle, lamp);
        Add(ForestBiome.FireSwamp, ProgressFeats.Labyrinth, new BiomePenalty(PenaltyKind.Fire, 8.0f),
            Landmark.HydraLair, "meef_stroganoff");
        Add(ForestBiome.Glacier, ProgressFeats.Yeti, new BiomePenalty(PenaltyKind.Frost, 1.0f),
            Landmark.AuroraPalace, "alpha_yeti_fur");
        Add(ForestBiome.Highlands, ProgressFeats.Merge, new BiomePenalty(PenaltyKind.AcidRain, 0.5f),
            Landmark.TrollCaves, "uberous_soil");
        Add(ForestBiome.SnowyForest, ProgressFeats.Lich, new BiomePenalty(PenaltyKind.Frost, 0.0f),
            Landmark.YetiLair, tower);
        Add(ForestBiome.Swamp, ProgressFeats.Lich, new BiomePenalty(PenaltyKind.Hunger, 1.0f),
            Landmark.Labyrinth, tower);
        Add(ForestBiome.Thornlands, ProgressFeats.Troll, new BiomePenalty(PenaltyKind.AcidRain, 1.0f),
            Landmark.FinalCastle, lamp);
    }

    internal static BiomeLock Find(Level level, BlockPos pos, Player player)
    {
        BiomeLock found = level.GetBiome(pos) is TwilightBiome biome ? s_locks[(int)biome.Kind] : null;
        return found == null || found.Key.IsDoneBy(player) ? null : found;
    }

    private static void Add(ForestBiome biome, Feat key, BiomePenalty penalty, Landmark hint, string icon) =>
        s_locks[(int)biome] = new BiomeLock(key, penalty, hint, icon);
}
