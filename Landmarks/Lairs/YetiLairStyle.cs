using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Hills;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Landmarks.Lairs;

internal sealed class YetiLairStyle : LandmarkStyle
{
    private readonly HillSize _size = new()
    {
        Level = 2, Height = 18, Spikes = SpikeKinds.YetiLair,
        Monsters = new List<MobSpawnerData> { new(5, LairMonsters.Yeti.GameType, 1, 2) }
    };

    internal override int Reach => 4;
    internal override LandmarkClearance Clearance => new(2, LandUse.Underground | LandUse.Plants);
    protected override bool IsCentered => false;

    internal override void AddShapes(LandmarkPlan plan, List<TerrainShape> shapes) =>
        shapes.Add(new YetiVault(plan.Bounds));

    internal override List<MobSpawnerData> GetMonsters(int list) => _size.Monsters;

    protected override void Lay(LandmarkLayout layout) => layout.Add(new YetiLairPiece(layout.Start, _size));
}
