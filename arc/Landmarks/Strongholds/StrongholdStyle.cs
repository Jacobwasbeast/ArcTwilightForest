using System.Collections.Generic;
using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class StrongholdStyle : LandmarkStyle
{
    private const int HighEntrance = 6;
    private const int LowEntrance = 10;

    private readonly List<MobSpawnerData> _monsters = new()
    {
        new(10, LairMonsters.BlockChainGoblin.GameType, 1, 2), new(5, LairMonsters.LowerGoblinKnight.GameType, 1, 2),
        new(10, LairMonsters.HelmetCrab.GameType, 2, 4), new(10, LairMonsters.SlimeBeetle.GameType, 2, 3),
        new(2, TwilightMonsters.RedcapSapper.GameType, 1, 2), new(10, TwilightMonsters.Kobold.GameType, 2, 4),
        new(5, EntityType.Creeper, 1, 2), new(5, EntityType.Slime, 4, 4)
    };

    internal override int Reach => 7;
    internal override int Margin => GroundMargin;
    internal override int HighestMob => TerrainHeights.SeaLevel - 1;
    internal override LandmarkClearance Clearance => new(3, LandUse.Underground | LandUse.Plants);

    internal override List<MobSpawnerData> GetMonsters(int list) => list == 0 ? _monsters : NoMobs;

    protected override void Lay(LandmarkLayout layout)
    {
        int depth = layout.Random.NextInt(3) == 0 ? HighEntrance : LowEntrance;
        var entrance = new EntranceHall(layout.Start.Offset(-1, -depth, 0));
        layout.Add(entrance);
        entrance.Grow(new StrongholdGrowth(layout, entrance.Box));
    }
}
