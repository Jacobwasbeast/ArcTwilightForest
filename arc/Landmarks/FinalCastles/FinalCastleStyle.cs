using System.Collections.Generic;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class FinalCastleStyle : LandmarkStyle
{
    internal override int Reach => 14;
    internal override int Margin => GroundMargin;
    internal override LandmarkClearance Clearance => new(4, LandUse.Surface);

    internal override List<MobSpawnerData> GetMonsters(int list) => NoMobs;

    protected override void Lay(LandmarkLayout layout)
    {
        var keep = new CastleKeep(layout.Start);
        layout.Add(keep);
        keep.Grow(layout);
    }
}
