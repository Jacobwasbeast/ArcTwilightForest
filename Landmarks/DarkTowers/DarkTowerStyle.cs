using System.Collections.Generic;
using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Mobs.Monsters.Tower;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal sealed class DarkTowerStyle : LandmarkStyle
{
    private const int CornerShift = 10;

    private readonly List<MobSpawnerData> _monsters = new()
    {
        new(10, TowerMonsters.Golem.GameType, 1, 2), new(10, EntityType.Skeleton, 1, 2),
        new(5, EntityType.Creeper, 1, 1), new(2, EntityType.EnderMan, 1, 2), new(1, EntityType.Witch, 1, 1),
        new(10, TowerMonsters.Ghastling.GameType, 1, 2), new(10, TowerMonsters.Broodling.GameType, 4, 4),
        new(10, LairMonsters.PinchBeetle.GameType, 1, 1)
    };

    private readonly List<MobSpawnerData> _guards = new() { new(10, TowerMonsters.Ghastguard.GameType, 1, 2) };
    private readonly List<MobSpawnerData> _swimmers = new() { new(10, EntityType.Squid, 4, 4) };

    internal override int Reach => 7;
    internal override int Margin => GroundMargin;
    internal override LandmarkClearance Clearance => new(1, LandUse.Surface);
    protected override bool FollowsGround => true;

    internal override List<MobSpawnerData> GetMonsters(int list) => list switch
    {
        0 => _monsters,
        TowerRoof.GuardList => _guards,
        _ => NoMobs
    };

    internal override List<MobSpawnerData> GetWaterMobs() => _swimmers;

    protected override void Lay(LandmarkLayout layout)
    {
        BlockPos corner = layout.Start.Offset(CornerShift, 0, CornerShift);
        var tower = new MainTower(0, corner, Direction.North, layout.Random);
        layout.Add(tower);
        tower.Grow(layout);
    }
}
