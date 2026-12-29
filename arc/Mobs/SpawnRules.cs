using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs;

internal static class SpawnRules
{
    internal const int NightLight = 8;
    private const int SkyLight = 32;

    internal static bool IsDark(Entity mob, int light)
    {
        var pos = new BlockPos(mob);
        return mob.Level.GetBrightness(LightLayerVariety.Sky, pos) <= mob.Level.Random.NextInt(SkyLight) &&
               mob.Level.GetRawBrightness(pos) <= mob.Level.Random.NextInt(light);
    }

    internal static bool IsOnSpawnableGround(Entity mob) =>
        mob.Level.GetBlockState(new BlockPos(mob).Below()).IsValidSpawn(mob);

    internal static bool IsInHedgeMaze(Entity mob)
    {
        return mob.Level.Dimension.GetDimensionType() == TwilightWorld.Forest &&
               LandmarkPicker.Pick(mob.Level, Mth.Floor(mob.X) >> 4, Mth.Floor(mob.Z) >> 4) == Landmark.HedgeMaze;
    }
}
