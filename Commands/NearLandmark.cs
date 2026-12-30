using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Server.Commands;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Commands;

internal readonly record struct NearLandmark(LandmarkPlan Plan, Landmark Kind, BlockPos Center)
{
    internal static NearLandmark? Find(CommandSource source)
    {
        BlockPos center = LandmarkGrid.GetNearestCenter(Mth.Floor(source.X) >> 4, Mth.Floor(source.Z) >> 4);
        int chunkX = center.X >> 4;
        int chunkZ = center.Z >> 4;
        return LandmarkAtlas.Of(source.Level)?.FindLandmark(chunkX, chunkZ, IsRuling) is { } plan
            ? new NearLandmark(plan, LandmarkPicker.Pick(source.Level, chunkX, chunkZ), center)
            : null;
    }

    internal bool Holds(CommandSource source) => Plan.Contains(new BlockPos(source.X, source.Y, source.Z));

    private static bool IsRuling(LandmarkPlan plan) => plan.Style.RulesMobs;
}
