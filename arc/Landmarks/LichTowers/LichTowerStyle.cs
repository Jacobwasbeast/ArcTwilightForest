using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Mobs.Monsters.Rising;
using ArcTwilightForest.Mobs.Monsters.Tome;
using ConsolesForever.Entities;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class LichTowerStyle : LandmarkStyle
{
    private const int GroundReach = 32;
    private const int GroundLines = 4;
    private const int ChunkEnd = 15;
    private const int YardDrop = 5;
    private const int FootingDepth = -5;

    private readonly List<MobSpawnerData> _yard = new() { new(2, GraveMonsters.RisingZombie.GameType, 1, 2) };

    private readonly List<MobSpawnerData> _indoors = new()
    {
        new(10, EntityType.Zombie, 1, 2), new(10, EntityType.Skeleton, 1, 2), new(1, EntityType.Creeper, 1, 1),
        new(1, EntityType.EnderMan, 1, 2), new(10, TomeMonsters.DeathTome.GameType, 2, 3),
        new(1, EntityType.Witch, 1, 1)
    };

    internal override int Reach => 8;
    internal override int Margin => GroundMargin;
    internal override bool IsLichTower => true;
    internal override LandmarkClearance Clearance => new(0.0f, LandUse.Surface | LandUse.Plants);

    internal override List<MobSpawnerData> GetMonsters(int list) => list switch
    {
        PartRole.YardSpawns => _yard,
        PartRole.IndoorSpawns => _indoors,
        _ => NoMobs
    };

    internal override void AddShapes(LandmarkPlan plan, List<TerrainShape> shapes)
    {
        int highest = FindFloor(plan) - 2;
        foreach (LandmarkPiece piece in plan.Pieces)
        {
            if (piece is YardSoil)
                shapes.Add(new BeardShape(piece.Box, BeardKind.Bury, FootingDepth - YardDrop, highest));
            else if (piece is TowerPart { IsBuried: true })
                shapes.Add(new BeardShape(piece.Box, BeardKind.Bury, FootingDepth, highest));
        }
    }

    private static int FindFloor(LandmarkPlan plan)
    {
        foreach (LandmarkPiece piece in plan.Pieces)
        {
            if (piece is TowerFoyer)
                return piece.Box.Y0;
        }

        return 0;
    }

    protected override void Lay(LandmarkLayout layout) => new TowerPlanner(layout).Lay();

    protected override int FindHeight(GroundLevels ground, int x, int z)
    {
        int chunkX = x & ~ChunkEnd;
        int chunkZ = z & ~ChunkEnd;
        return ground.GetAverage(chunkX - GroundReach, chunkZ - GroundReach, chunkX + ChunkEnd + GroundReach,
            chunkZ + ChunkEnd + GroundReach, GroundLines);
    }
}
