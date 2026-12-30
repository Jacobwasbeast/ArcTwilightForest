using System;
using ArcTwilightForest.Landmarks.Templates;
using ArcTwilightForest.Loading;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Camps;

internal sealed class CampPlanner
{
    private const string Folder = "camp/";
    private const string Start = "structure_start";
    private const string Paths = "camp/path/";
    private const string Decoration = "deco";
    private const string Racks = "rack";
    private const string RackPath = "rack_path";
    private const string DeadEnd = "empty";
    private const string Lumber = "camp/deco/lumber";
    private const int HighFloor = 1;
    private const int LowFloor = 2;
    private const int GroundLines = 2;

    private static readonly Deferred<TemplatePools> s_pools = new(() => new TemplatePools("camp"));

    private readonly LandmarkLayout _layout;

    internal CampPlanner(LandmarkLayout layout) => _layout = layout;

    internal void Lay()
    {
        Random random = _layout.Random;
        Direction top = DirectionPlane.Horizontal.GetRandomDirection(random);
        string name = s_pools.Value[Start].Pick(random);
        BoundingBox flat = JoinedTemplate.Find(name, _layout.Start, Direction.UP, top, Folder + Start, random).Spot.Box;
        int ground = _layout.Ground.GetAverage(flat.X0, flat.Z0, flat.X1, flat.Z1, GroundLines) + 1;
        var foot = new BlockPos(_layout.Start.X, _layout.Start.Y + ground - flat.Y0, _layout.Start.Z);
        JoinedTemplate fire = JoinedTemplate.Find(name, foot, Direction.UP, top, Folder + Start, random);
        Add(fire, Start);
    }

    private static bool IsLow(string name) => name.StartsWith(Folder + Decoration, StringComparison.Ordinal) &&
                                              !name.StartsWith(Lumber, StringComparison.Ordinal);

    private void Add(JoinedTemplate part, string pool)
    {
        _layout.Add(part.Name.StartsWith(Paths, StringComparison.Ordinal)
            ? new CampPath(part.Spot)
            : new CampPlot(part, IsLow(part.Name) ? LowFloor : HighFloor, _layout.Random));
        foreach (TemplateJoint joint in part.Spare)
            Extend(joint, pool == RackPath && joint.Pool == Folder + Decoration ? Folder + Racks : joint.Pool);
    }

    private void Extend(TemplateJoint joint, string pool)
    {
        if (pool == DeadEnd)
            return;
        pool = pool[Folder.Length..];
        Random random = _layout.Random;
        JoinedTemplate next = JoinedTemplate.Find(s_pools.Value[pool].Pick(random), joint, joint.Target, random);
        if (next != null && _layout.FindCollision(next.Spot.Box) == null)
            Add(next, pool);
    }
}
