using System.Collections.Generic;
using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Landmarks.TrollCaves;

internal sealed class TrollCaveStyle : LandmarkStyle
{
    private const int Rise = 11;

    private readonly List<MobSpawnerData> _monsters = new()
    {
        new(5, EntityType.Creeper, 1, 2), new(10, EntityType.Skeleton, 1, 2),
        new(20, LairMonsters.Troll.GameType, 1, 2), new(5, EntityType.Witch, 1, 1)
    };

    internal override int Reach => 6;
    internal override int Margin => GroundMargin;
    internal override LandmarkClearance Clearance => new(4, LandUse.None);
    protected override bool IsCentered => false;

    internal override List<MobSpawnerData> GetMonsters(int list) => list == 0 ? _monsters : NoMobs;

    protected override void Lay(LandmarkLayout layout)
    {
        var hall = new TrollHall(layout.Start.Above(Rise));
        layout.Add(hall);
        hall.Grow(layout);
    }
}
