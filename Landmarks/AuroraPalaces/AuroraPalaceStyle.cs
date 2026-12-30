using System.Collections.Generic;
using ArcTwilightForest.Mobs.Monsters.Ice;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal sealed class AuroraPalaceStyle : LandmarkStyle
{
    private const int Lift = 40;

    private readonly List<MobSpawnerData> _monsters = new()
    {
        new(10, IceMonsters.SnowGuardian.GameType, 1, 2), new(10, IceMonsters.StableCore.GameType, 1, 2),
        new(5, IceMonsters.UnstableCore.GameType, 1, 2)
    };

    internal override int Reach => 5;
    internal override LandmarkClearance Clearance => new(2, LandUse.Surface);

    internal override List<MobSpawnerData> GetMonsters(int list) => list == 0 ? _monsters : NoMobs;

    protected override void Lay(LandmarkLayout layout) =>
        new PalaceKeep(layout.Start.Offset(PalaceTower.Width, Lift, PalaceTower.Width), layout.Random).Grow(layout);
}
