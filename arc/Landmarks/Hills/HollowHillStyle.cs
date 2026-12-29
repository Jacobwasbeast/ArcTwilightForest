using System;
using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Shaping;
using ConsolesForever.Core;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Landmarks.Hills;

internal sealed class HollowHillStyle : LandmarkStyle
{
    private const double SpawnRadius = 0.975;

    private readonly HillSize _size;

    internal HollowHillStyle(HillSize size) => _size = size;

    internal override int Reach => _size.Reach;
    internal override LandmarkClearance Clearance => new(_size.Level, LandUse.Underground);

    internal override void AddShapes(LandmarkPlan plan, List<TerrainShape> shapes) =>
        shapes.Add(new HillMound(plan.Bounds, _size.Level));

    internal override List<MobSpawnerData> GetMonsters(int list) => _size.Monsters;

    internal override bool HasMonsters(LandmarkPlan plan, BlockPos pos)
    {
        BoundingBox box = plan.Bounds;
        double alongX = (pos.X - box.X0) * 2.0 / (box.X1 - box.X0) - 1.0;
        double alongY = (pos.Y - box.Y0) / (double)(box.Y1 - box.Y0);
        double alongZ = (pos.Z - box.Z0) * 2.0 / (box.Z1 - box.Z0) - 1.0;
        return Math.Sqrt(alongX * alongX + alongY * alongY + alongZ * alongZ) < SpawnRadius;
    }

    protected override void Lay(LandmarkLayout layout) => layout.Add(new HollowHillPiece(layout.Start, _size));
}
