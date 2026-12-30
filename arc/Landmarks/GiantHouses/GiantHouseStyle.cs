using System.Collections.Generic;
using ArcTwilightForest.Mobs.Monsters.Giants;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels.Biomes;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.GiantHouses;

internal sealed class GiantHouseStyle : LandmarkStyle
{
    internal const int Altitude = TerrainHeights.SeaLevel + 168;

    private const int TreeRange = 5;
    private const int TreeAhead = 40;
    private const int TreeBehind = -8;

    private readonly List<MobSpawnerData> _monsters = new()
    {
        new(10, GiantMonsters.Miner.GameType, 1, 1), new(10, GiantMonsters.Armored.GameType, 1, 1)
    };

    internal override int Reach => 5;
    internal override LandmarkClearance Clearance => new(1, LandUse.None);
    protected override bool IsCentered => false;

    internal override List<MobSpawnerData> GetMonsters(int list) => list == 0 ? _monsters : NoMobs;

    protected override void Lay(LandmarkLayout layout)
    {
        var house = new GiantHouse(layout.Start.X, layout.Start.Z);
        layout.Add(house);
        BoundingBox box = house.Box;
        layout.Add(new GiantCloud(box.X0, box.Y0 + GiantHouse.CloudDepth - 1, box.Z0));
        Random random = layout.Random;
        int ahead = random.NextBoolean() ? TreeAhead : TreeBehind;
        layout.Add(new GiantTree(box.X0 + ahead, box.Z0 + PickOffset(random)));
        ahead = random.NextBoolean() ? TreeAhead : TreeBehind;
        layout.Add(new GiantTree(box.X0 + PickOffset(random), box.Z0 + ahead));
    }

    private static int PickOffset(Random random) =>
        (random.NextInt(TreeRange) - random.NextInt(TreeRange)) * GiantHouse.Block;
}
