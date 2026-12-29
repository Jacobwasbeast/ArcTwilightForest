using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Mazes;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal sealed class LabyrinthStyle : LandmarkStyle
{
    private const int Shift = 5;
    private const int UpperDepth = 14;
    private const int LowerDepth = 24;
    private const int Entrance = 11;

    private readonly List<MobSpawnerData> _monsters = new()
    {
        new(20, TwilightMonsters.Minotaur.GameType, 2, 3), new(10, EntityType.CaveSpider, 1, 2),
        new(10, EntityType.Creeper, 1, 2), new(10, TwilightMonsters.MazeSlime.GameType, 2, 4),
        new(1, EntityType.EnderMan, 1, 2), new(10, LairMonsters.FireBeetle.GameType, 1, 2),
        new(10, LairMonsters.SlimeBeetle.GameType, 1, 2), new(10, LairMonsters.PinchBeetle.GameType, 1, 1)
    };

    internal override int Reach => 5;
    internal override int Margin => GroundMargin;
    internal override LandmarkClearance Clearance => new(3, LandUse.Underground | LandUse.Plants);

    internal override void AddShapes(LandmarkPlan plan, List<TerrainShape> shapes) =>
        shapes.Add(new LabyrinthMound(plan.Bounds));

    internal override List<MobSpawnerData> GetMonsters(int list) => list == 0 ? _monsters : NoMobs;

    protected override void Lay(LandmarkLayout layout)
    {
        BlockPos middle = layout.Start.Offset(Shift, 0, Shift);
        var upper = new LabyrinthFloor(middle.Below(UpperDepth), false, Entrance, Entrance, layout.Random);
        MazeRoom exit = upper.Rooms[1];
        var lower = new LabyrinthFloor(middle.Offset(1, -LowerDepth, 1), true, exit.X, exit.Z, layout.Random);
        layout.Add(upper);
        layout.Add(lower);
        lower.Furnish(layout);
        upper.Furnish(layout);
        layout.Add(new LabyrinthShaft(middle.Offset(1, 0, 1), layout.Random));
        layout.Add(new LabyrinthEntrance(middle, layout.Random));
    }
}
