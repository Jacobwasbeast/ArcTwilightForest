using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Mobs;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Feats;

internal readonly record struct DefeatClue(FeatClue Clue, MobKind Kind, Landmark? Place)
{
    internal bool IsPlacedAt(Entity victim) => Place is not { } place ||
                                               LandmarkAtlas.Of(victim.Level) is { } atlas &&
                                               atlas.IsInside(place, new BlockPos(victim));
}
